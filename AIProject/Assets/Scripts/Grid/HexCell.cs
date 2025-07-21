using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// base hex cell class
public class HexCell : MonoBehaviour
{
    // variables relating to pathfinding
    [Header("Pathfinding")]
    [SerializeField] protected HexCoordinates coordinates;
    [SerializeField] public int g;
    [SerializeField] public float h;
    [SerializeField] public virtual float H => h;
    [SerializeField] public virtual float F => g + h;
    [SerializeField] protected bool containsObstacle;

    // variables to track buidling present
    [Header("Buildings")]
    [SerializeField] protected bool containsBuilding = false;
    [SerializeField] private bool isCampfire;

    // variables for resource and display of resource
    [Header("Resources")]
    [SerializeField] protected Dictionary<ResourceType, int> resources = new Dictionary<ResourceType, int>();
    [SerializeField] public StorageDisplay foodStore;
    [SerializeField] public StorageDisplay woodStore;
    [SerializeField] public StorageDisplay stoneStore;
    [SerializeField] protected Mesh resourceMesh;
    [SerializeField] protected Mesh noResourceMesh;

    // variables for agents use of cells
    [Header("Cell Use")]
    protected int restRating;
    public int RestRating => restRating;
    protected int restCapacity;
    public int RestCapacity => restCapacity;
    protected int heatRating;
    [SerializeField] protected bool isTrackingAgents = false;
    [SerializeField] private List<Agent> agentsPresent;
    [SerializeField] private List<GoapAgent> goapAgentsPresent;
    private int agentsAssignedToRest = 0;
    public bool CapcityReached => agentsAssignedToRest >= restCapacity;

    [SerializeField] VillageManager villageManager = null;

    [SerializeField] private LayerMask agentLayer;

    #region setup

    public void Initialise()
    {
        if (isCampfire)
        {
            restRating = 1;
            restCapacity = 10;
            heatRating = 5;

            StorageDisplay[] stores = GetComponentsInChildren<StorageDisplay>();

            foodStore = stores.FirstOrDefault(display => display.resoureType == ResourceType.Food);
            woodStore = stores.FirstOrDefault(display => display.resoureType == ResourceType.Wood);
            stoneStore = stores.FirstOrDefault(display => display.resoureType == ResourceType.Stone);
            return;
        }
    }

    #endregion

    #region pathfinding

    // for allocating coordinates
    public void SetCoordinates(HexCoordinates _coordinates)
    {
        coordinates = _coordinates;
    }

    // fetching coordinates script
    public HexCoordinates GetCoordinates()
    {
        return coordinates;
    }

    // fetching cooardincates vector
    public Vector3 GetCoordinatesVec()
    {
        return coordinates.GetCoordinatesVec();
    }

    public void SetG(int g)
    {
        this.g = g;
    }

    public void SetH(int h)
    {
        this.h = h;
    }

    public bool CheckNavigable()
    {
        return !containsObstacle;
    }

    public virtual bool BuildBlocked()
    {
        return containsBuilding || containsObstacle || isCampfire;
    }

    public virtual void AddObstacle()
    {
        containsObstacle = true;
    }

    #endregion

    #region state

    public bool CanHeat()
    {
        return heatRating > 0;
    }

    public bool CanRest()
    {
        return restRating > 0;
    }

    public bool IsCampfire()
    {
        return isCampfire;
    }

    public void SetCampfire()
    {
        isCampfire = true;
        agentsPresent.Clear();
        goapAgentsPresent.Clear();
        isTrackingAgents = true;

        Initialise();
    }

    public void SetManager(VillageManager _villageManager)
    {
        villageManager = _villageManager;

        foreach (ObjectColour colourObject in GetComponentsInChildren<ObjectColour>())
        {
            colourObject.Intialise(villageManager.Colour);
        }
    }

    public VillageManager GetManager()
    {
        return villageManager;
    }

    public void SetUpResources(Dictionary<ResourceType, int> _resources)
    {
        resources = _resources;

        if (resources.Count() > 0)
        {
            if (_resources.ContainsKey(ResourceType.Food) && _resources.GetValueOrDefault(ResourceType.Food) > 0)
            {
                UpdateMesh(resourceMesh);
            }
            else
            {
                UpdateMesh(noResourceMesh);
            }

            if (_resources.ContainsKey(ResourceType.Wood) && this is Land)
            {
                (this as Land).UpdateIsWooded(false);
            }
        }
        else
        {
            UpdateMesh(noResourceMesh);
        }
    }

    // change appearance
    public void UpdateMesh(Mesh mesh)
    {
        GetComponent<MeshFilter>().mesh = mesh;
    }

    public StorageDisplay GetStore(ResourceType type)
    {
        switch(type)
        {
            case ResourceType.Food:
                return foodStore;
            case ResourceType.Wood:
                return woodStore;
            case ResourceType.Stone:
                return stoneStore;
            default:
                return null;
        }
    }

    public List<ResourceType> GetResourceTypes()
    {
        return resources.Keys.ToList();
    }

    public int GetResourceCount(ResourceType resourceType)
    {
        if (resources.ContainsKey(resourceType))
        {
            return resources[resourceType];
        }

        return 0;
    }

    public bool HasResource(ResourceType resourceType)
    {
        return GetResourceCount(resourceType) != 0;
    }

    public virtual void UpdateResource(ResourceType resourceType, int change)
    {
        if (resources.ContainsKey(resourceType))
        {
            resources[resourceType] += change;
        }
        else if (change > 0)
        {
            if (resourceType == ResourceType.Wood)
            {
                if (isCampfire) return;
                (this as Land).UpdateIsWooded(true);
            }

            resources.Add(resourceType, change);
        }
        else return;

        if (resources[resourceType] > 0)
        {
            UpdateMesh(resourceMesh);
        }
        else
        {
            resources.Remove(resourceType);

            if (resources.Count == 0)
            {
                UpdateMesh(noResourceMesh);
            }
            
            if (resourceType == ResourceType.Wood)
            {
                (this as Land).UpdateIsWooded(false);
            }
            if (resourceType == ResourceType.Stone)
            {
                (this as Land).MineSpent();
            }
        }
    }

    #endregion

    private void OnTriggerEnter(Collider other)
    {
        if (isTrackingAgents)
        {
            try
            {
                agentsPresent.Add(other.gameObject.GetComponent<Agent>());
                goapAgentsPresent.Add(other.gameObject.GetComponent<GoapAgent>());
            }
            catch { }

            agentsPresent = ListExtensions.ValidateList(agentsPresent);
            goapAgentsPresent = ListExtensions.ValidateList(goapAgentsPresent);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (isTrackingAgents)
        {
            try
            {
                agentsPresent.Remove(other.gameObject.GetComponent<Agent>());
            }
            catch { }

            agentsPresent = ListExtensions.ValidateList(agentsPresent);
        }
    }

    public void ProgressTime()
    {
        for (int i = 0; i < agentsPresent.Count; i++)
        {
            agentsPresent[i].ChangeTemp(heatRating);

            if (i < restCapacity) agentsPresent[i].ChangeRest(restRating);
        }
    }

    public bool SpaceForRest()
    {
        return agentsPresent.Count < restCapacity;
    }

    public void RemovedAgent()
    {
        // an agent is unassigned from this rest place

        agentsAssignedToRest = Mathf.Clamp(agentsAssignedToRest--, 0, restCapacity - 1);
    }

    public void AgentAssigned()
    {
        agentsAssignedToRest = Mathf.Clamp(agentsAssignedToRest++, 1, restCapacity);
    }
}
