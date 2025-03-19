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
    [SerializeField] private Mesh resourceMesh;
    [SerializeField] private Mesh noResourceMesh;

    [SerializeField] private LayerMask agentLayer;

    #region setup

    public void Initialise()
    {
        if (isCampfire)
        {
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
        return /*!containsBuilding &&*/ !containsObstacle;
    }

    public virtual void AddObstacle()
    {
        containsObstacle = true;
    }

    #endregion

    #region state


    public bool IsCampfire()
    {
        return isCampfire;
    }

    public void SetCampfire()
    {
        isCampfire = true;

        Initialise();
    }

    public void SetUpResources(Dictionary<ResourceType, int> _resources)
    {
        resources = _resources;

        if (resources.Count() > 0)
        {
            UpdateMesh(resourceMesh);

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
        return (resources.ContainsKey(resourceType) && resources[resourceType] > 0);
    }

    public void UpdateResource(ResourceType resourceType, int change)
    {
        if (resources.ContainsKey(resourceType))
        {
            resources[resourceType] += change;
        }
        else if (change > 0)
        {
            resources.Add(resourceType, change);

            if (resourceType == ResourceType.Wood)
            {
                (this as Land).UpdateIsWooded(true);
            }
        }
        else return;

        if (resources[resourceType] > 0)
        {
            UpdateMesh(resourceMesh);
        }
        else
        {
            resources.Remove(resourceType);

            if (resources.Count > 0)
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
}
