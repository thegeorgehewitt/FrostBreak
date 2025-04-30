//using System.Collections;
//using System.Collections.Generic;
//using System.Linq;
//using Unity.VisualScripting;
//using UnityEngine;
//using UnityEngine.UI;

//public class VillageResources : MonoBehaviour
//{
//    [SerializeField] private GameObject villageUI;
//    [SerializeField] private GameObject UIPrefab;
//    [SerializeField] private GameObject villageInfoHolder;

//    private int currentPopulation = 0;
//    private List<GoapVillager> goapVillagers = new();
//    [SerializeField] private GoapVillager goapVillagerPrefab;
//    [SerializeField] private BezierSpline splinePrefab;

//    private HexGrid grid;
//    private HexCell campCell;

//    private Dictionary<ResourceType, int> villageResources;

//    private int farmQuantity = 0;
//    private int mineQuantity = 0;
//    private int houseQuantity = 0;
//    private List<Land> houseList = new List<Land>();

//    [SerializeField] private ResourcesForBuilding resourceForFarm;
//    [SerializeField] private ResourcesForBuilding resourceForMine;
//    [SerializeField] private ResourcesForBuilding resourceForHouse;
//    [SerializeField] private ResourcesForBuilding resourceForHouseUpgrade;

//    private readonly int storageLimit = 50;

//    public void Initialise(HexCell campCell, HexGrid grid)
//    {
//        this.grid = grid;
//        this.campCell = campCell;

//        villageResources = new Dictionary<ResourceType, int>()
//        {
//            {ResourceType.Wood, 0}, {ResourceType.Stone, 0}, {ResourceType.Food, 0}
//        };

//        villageUI = Instantiate(UIPrefab, Vector3.zero, Quaternion.identity);
//        villageUI.transform.SetParent(villageInfoHolder.transform, false);
//        LayoutRebuilder.ForceRebuildLayoutImmediate(villageInfoHolder.transform as RectTransform);
//        villageUI.GetComponent<UpdateVillageUI>().Initialise(villageResources[ResourceType.Food], villageResources[ResourceType.Wood], villageResources[ResourceType.Stone], currentPopulation);

//        foreach (ResourceType resourceType in villageResources.Keys)
//        {
//            campCell.GetStore(resourceType).Initialise();
//            campCell.GetStore(resourceType).UpdateObjects(villageResources[resourceType]);
//        }

//        NewGoapVillager().roles.Add(Roles.CollectFood);
//        NewGoapVillager().roles.Add(Roles.CollectWood);
//        NewGoapVillager().roles.Add(Roles.CollectStone);
//    }

//    public GoapVillager NewGoapVillager()
//    {
//        GoapVillager newAgent = Instantiate<GoapVillager>(goapVillagerPrefab, grid.GetRandomNavigable().transform.position, Quaternion.identity, null);
//        BezierSpline newSpline = Instantiate<BezierSpline>(splinePrefab, grid.transform);
//        newAgent.Initialise(this, newSpline);

//        goapVillagers.Add(newAgent);
//        currentPopulation = goapVillagers.Count();
//        newAgent.name = "Agent" + goapVillagers.Count;
//        newSpline.name = newAgent.name + "Spline";
//        villageUI.GetComponent<UpdateVillageUI>().UpdatePopulation(currentPopulation);

//        return newAgent;
//    }

//    public void AgentDeath(GoapVillager agent)
//    {
//        goapVillagers.Remove(agent);
//        currentPopulation = goapVillagers.Count();
//        villageUI.GetComponent<UpdateVillageUI>().UpdatePopulation(currentPopulation);
//    }

//    public bool CheckResourceSufficient(ResourcesForBuilding resourceNeeded)
//    {
//        if (resourceNeeded.requriedStone <= villageResources[ResourceType.Stone] && resourceNeeded.requriedWood <= villageResources[ResourceType.Wood])
//        {
//            return true;
//        }

//        return false;
//    }

//    public void RemoveUsedResource(ResourcesForBuilding resource)
//    {
//        villageResources[ResourceType.Stone] = Mathf.Clamp(villageResources[ResourceType.Stone] - resource.requriedStone, 0, storageLimit);
//        villageUI.GetComponent<UpdateVillageUI>().UpdateResource(ResourceType.Stone, villageResources[ResourceType.Stone]);

//        villageResources[ResourceType.Wood] = Mathf.Clamp(villageResources[ResourceType.Wood] - resource.requriedWood, 0, storageLimit);
//        villageUI.GetComponent<UpdateVillageUI>().UpdateResource(ResourceType.Wood, villageResources[ResourceType.Wood]);
//    }

//    public Land GetRestPlace(HexCell currentCell)
//    {
//        if (houseList.Count == 0) return campCell as Land;

//        taskAgentCell = currentCell;

//        List<Land> sortedHouses = houseList;
//        sortedHouses.Sort(CompareDistances);

//        foreach (Land house in sortedHouses)
//        {
//            if (house.SpaceForRest()) return house;
//        }

//        return campCell as Land;
//    }
//    public int CompareDistances(HexCell cell1, HexCell cell2, HexCell currentCell)
//    {
//        if (cell1 == cell2) return 0;

//        if (cell1 == null) return -1;
//        if (cell2 == null) return 1;

//        float dist1 = AStar.GetEstimatedPathcost(currentCell, cell1);
//        float dist2 = AStar.GetEstimatedPathcost(currentCell, cell2);

//        if (dist1 > dist2) return -1;
//        if (dist2 > dist1) return 1;

//        return 0;
//    }
//}
