using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime.Tree;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.TextCore.Text;
using UnityEngine.UI;

// class to store data relating to village and knowledge of villagers

public class VillageManager : MonoBehaviour
{
    [Header("World References")]
    private HexGrid grid;
    private HexCell campCell;

    [Header("Villagers")]
    [SerializeField] private Agent agentPrefab;
    [SerializeField] private GoapVillager goapVillagerPrefab;
    [SerializeField] private BezierSpline splinePrefab;
    private List<GoapVillager> goapVillagers = new();
    public int CurrentPopulation => goapVillagers.Count;
    public List<GoapVillager> AvailableVillagers => goapVillagers.Where(v => v.roles.Count() == 0).ToList();
    private HexCell taskAgentCell;

    [Header("Resources")]
    private Dictionary<ResourceType, int> villageResources = new Dictionary<ResourceType, int>() {{ResourceType.Wood, 0}, {ResourceType.Stone, 0}, {ResourceType.Food, 0}};
    private readonly int storageLimit = 50;

    [Header("Land")]
    private List<Land> houseList = new List<Land>();
    public int GetHouseCapacity()
    {
        int sum = 0;
        foreach(Land house in houseList)
        {
            sum += house.RestCapacity;
        }
        return sum;
    }
    public int FarmCount { get; private set; }
    public UnityEvent OnLocationUpdated;
    private VillageColour villageColour;
    public VillageColour Colour => villageColour;

    [Header("UI")]
    [SerializeField] private GameObject UIPrefab;
    [SerializeField] private GameObject villageUI;


    #region setup

    // set up village manager and UI
    public void Initialise(GameObject villageInfoHolder, VillageColour villageColour)
    {
        gameObject.name = villageColour + " Village";

        // get world references
        grid = FindObjectOfType<HexGrid>();
        campCell = grid.GetCampfireCell(this);


        // set up village UI
        villageUI = Instantiate(UIPrefab, Vector3.zero, Quaternion.identity);
        villageUI.transform.SetParent(villageInfoHolder.transform, false);
        LayoutRebuilder.ForceRebuildLayoutImmediate(villageInfoHolder.transform as RectTransform);
        villageUI.GetComponent<UpdateVillageUI>().Initialise(villageColour.ToString() + " Village", villageResources[ResourceType.Food], villageResources[ResourceType.Wood], villageResources[ResourceType.Stone], CurrentPopulation);


        // intitialise stores
        foreach (ResourceType resourceType in villageResources.Keys)
        {
            campCell.GetStore(resourceType).Initialise();
            campCell.GetStore(resourceType).UpdateObjects(villageResources[resourceType]);
        }

        this.villageColour = villageColour;
        foreach (ObjectColour colourObject in campCell.transform.GetComponentsInChildren<ObjectColour>())
        {
            colourObject.Intialise(villageColour);
        }

        // spawn agents
        NewGoapVillager();
        NewGoapVillager();
        NewGoapVillager();

        GetComponent<GoapVillage>().Initialise(this);
    }

    #endregion

    #region create/destroy agent

    // create new goap agent
    public GoapVillager NewGoapVillager()
    {
        GoapVillager newAgent = Instantiate<GoapVillager>(goapVillagerPrefab, grid.GetRandomNavigable().transform.position, Quaternion.identity, null);
        BezierSpline newSpline = Instantiate<BezierSpline>(splinePrefab, grid.transform);
        newAgent.name = "Agent" + (CurrentPopulation + 1);
        newAgent.Initialise(this, newSpline);

        goapVillagers.Add(newAgent);
        newSpline.name = newAgent.name + "Spline";
        villageUI.GetComponent<UpdateVillageUI>().UpdatePopulation(CurrentPopulation);

        if (houseList.Count > 0 && houseList.Any(h => !h.CapcityReached))
        {
            foreach (HexCell house in houseList)
            {
                if (house.CapcityReached) continue;

                house.AgentAssigned();
                newAgent.AssignRestPlace(house);

                break;
            }
        }

        return newAgent;
    }
    
    public void AgentDeath(GoapVillager agent)
    {
        agent.assignedRest.RemovedAgent();

        goapVillagers.Remove(agent);

        villageUI.GetComponent<UpdateVillageUI>().UpdatePopulation(CurrentPopulation);
    }

    #endregion

    #region building

    public void NewFarm()
    {
        FarmCount++;
        grid.PlaceFarm(this);
        OnLocationUpdated?.Invoke();
    }

    public void NewMine()
    {
        grid.PlaceMine(this);
        OnLocationUpdated?.Invoke();
    }

    public void NewHouse()
    {
        houseList.Add(grid.PlaceHouse(this));
        OnLocationUpdated?.Invoke();

        if (goapVillagers.Any(g => g.assignedRest == GetCampfire()))
        {
            foreach(GoapVillager villager in goapVillagers.Where(g => g.assignedRest == GetCampfire()))
            {
                villager.assignedRest = houseList.Last();
                houseList.Last().AgentAssigned();

                if (houseList.Last().CapcityReached) break;
            }
        }
    }

    public bool UpgradeHouse()
    {
        Land houseToUpgrade = HouseToUpgrade();
        if (houseToUpgrade != null)
        {
            grid.UpgradeHouse(HouseToUpgrade());
            OnLocationUpdated?.Invoke();

            if (goapVillagers.Any(g => g.assignedRest == GetCampfire()))
            {
                foreach (GoapVillager villager in goapVillagers.Where(g => g.assignedRest == GetCampfire()))
                {
                    villager.assignedRest = houseList.Last();
                    houseList.Last().AgentAssigned();

                    if (houseList.Last().CapcityReached) break;
                }
            }

            return true;
        }

        return false;
    }

    #endregion

    #region data access

    #region world


    public HexGrid GetGrid()
    {
        return grid;
    }

    public HexCell GetCampfire()
    {
        return campCell;
    }

    public Land GetRestPlace(HexCell currentCell)
    {
        if (houseList.Count == 0) return campCell as Land;

        taskAgentCell = currentCell;

        List<Land> sortedHouses = houseList;
        sortedHouses.Sort(CompareDistances);
        sortedHouses.Sort(CompareRestRating);

        foreach (Land house in sortedHouses)
        {
            if (house.SpaceForRest()) return house;
        }

        return campCell as Land;
    }

    public int CompareDistances(HexCell cell1, HexCell cell2)
    {
        if (cell1 == cell2) return 0;

        if (cell1 == null) return -1;
        if (cell2 == null) return 1;

        float dist1 = AStar.GetEstimatedPathcost(taskAgentCell, cell1);
        float dist2 = AStar.GetEstimatedPathcost(taskAgentCell, cell2);

        if (dist1 > dist2) return -1;
        if (dist2 > dist1) return 1;

        return 0;
    }

    public int CompareRestRating(HexCell cell1, HexCell cell2)
    {
        if (cell1 == cell2) return 0;

        if (cell1 == null) return -1;
        if (cell2 == null) return 1;

        if (cell1.RestRating > cell2.RestRating) return 1;
        if (cell1.RestRating < cell2.RestRating) return -1;

        return 0;
    }

    #endregion

    #region Resource Management

    // return quantity of given resource
    public bool GetResourceStored(ResourceType type)
    {
        return villageResources[type] > 0;
    }

    // update resource value
    public void ChangeResource(ResourceType type, int change)
    {
        villageResources[type] = Mathf.Clamp(villageResources[type] + change, 0, storageLimit - villageResources.Values.Sum());
        villageUI.GetComponent<UpdateVillageUI>().UpdateResource(type, villageResources[type]);

        campCell.GetStore(type).UpdateObjects(villageResources[type]);
    }

    // check if desired resource is stored
    public bool CheckSufficientResource(ResourceType type)
    {
        return villageResources[type] > 15 && villageResources[type] >= CurrentPopulation * 5;
    }

    // check if desired resource is stored
    public bool CheckSufficientFoodForGrowth()
    {
        return villageResources[ResourceType.Food] >= (CurrentPopulation + 1) * 5;
    }

    // check if resource for for building are available
    public bool CheckResourceSufficient(ResourcesForBuilding resourceNeeded)
    {
        if (resourceNeeded.requriedStone <= villageResources[ResourceType.Stone] && resourceNeeded.requriedWood <= villageResources[ResourceType.Wood])
        {
            return true;
        }

        return false;
    }

    // check if resource for for building are available
    public List<ResourceType> CheckResourceMissing(ResourcesForBuilding resourceNeeded)
    {
        List<ResourceType> result = new List<ResourceType>();

        if (resourceNeeded.requriedStone > villageResources[ResourceType.Stone])
        {
            result.Add(ResourceType.Stone);
        }
        else if (resourceNeeded.requriedWood > villageResources[ResourceType.Wood])
        {
            result.Add(ResourceType.Wood);
        }

        return result;        
    }


    // update stores after resource use
    public void RemoveUsedResource(ResourcesForBuilding resource)
    {
        villageResources[ResourceType.Stone] = Mathf.Clamp(villageResources[ResourceType.Stone] - resource.requriedStone, 0, storageLimit);
        villageUI.GetComponent<UpdateVillageUI>().UpdateResource(ResourceType.Stone, villageResources[ResourceType.Stone]);

        villageResources[ResourceType.Wood] = Mathf.Clamp(villageResources[ResourceType.Wood] - resource.requriedWood, 0, storageLimit);
        villageUI.GetComponent<UpdateVillageUI>().UpdateResource(ResourceType.Wood, villageResources[ResourceType.Wood]);
    }


    #endregion

    #endregion

    public Land HouseToUpgrade()
    {
        var basicHouses = houseList.Where(h => !h.IsHouseUpgraded());

        if (basicHouses.Any())
        {
            return basicHouses.First();
        }

        return null;
    }
}
