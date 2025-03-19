using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.TextCore.Text;

// class to store data relating to village and knowledge of villagers

public class VillageManager : MonoBehaviour
{
    // population and characters
    private List<Agent> agents;
    private int currentPopulation;
    [SerializeField] private int maxPopulation = 10;
    [SerializeField] private Agent agentPrefab;
    [SerializeField] private BezierSpline splinePrefab;

    // resources
    private Dictionary<ResourceType, int> villageResources;
    [SerializeField] private int foodForGrowth;
    private int farmQuantity = 0;
    private int mineQuantity = 0;
    [SerializeField] private ResourcesForBuilding resourceForFarm;
    [SerializeField] private ResourcesForBuilding resourceForMine;
    private readonly int storageLimit = 50;

    // UI
    [SerializeField] private Canvas canvas;

    // world
    private HexGrid grid;

    #region setup

    // set up village manager and UI
    public void Initialise()
    {
        villageResources = new Dictionary<ResourceType, int>()
        {
            {ResourceType.Wood, 0}, {ResourceType.Stone, 0}, {ResourceType.Food, 0}
        };

        foodForGrowth = 15;

        grid = FindObjectOfType<HexGrid>();

        agents = FindObjectsOfType<Agent>().ToList(); // get any existing agents in scene
        currentPopulation = agents.Count();

        canvas.GetComponent<UpdateUI>().Initialise(villageResources[ResourceType.Food], villageResources[ResourceType.Wood], villageResources[ResourceType.Stone], currentPopulation, GameManager.instance.GetDay());

        foreach (ResourceType resourceType in villageResources.Keys)
        {
            grid.GetCampfireCell().GetStore(resourceType).Initialise();
            grid.GetCampfireCell().GetStore(resourceType).UpdateObjects(villageResources[resourceType]);
        }

        NewAgent();
        NewAgent();
    }

    #endregion

    #region create/destroy agent

    // create new agent
    public void NewAgent()
    {
        Agent newAgent = Instantiate<Agent>(agentPrefab, grid.GetRandomNavigable().transform.position, Quaternion.identity, null);
        BezierSpline newSpline = Instantiate<BezierSpline>(splinePrefab, grid.transform);
        newAgent.Initialise(this, newSpline);

        agents.Add(newAgent);
        currentPopulation = agents.Count();
        newAgent.name = "Agent" + agents.Count;
        newSpline.name = newAgent.name + "Spline";
        canvas.GetComponent<UpdateUI>().UpdatePopulation(currentPopulation);
    }

    public void AgentDeath(Agent agent)
    {
        agents.Remove(agent);
        currentPopulation = agents.Count();
        canvas.GetComponent<UpdateUI>().UpdatePopulation(currentPopulation);
    }

    #endregion

    #region building

    private void NewFarm()
    {
        grid.PlaceFarm();
    }

    private void NewMine()
    {
        grid.PlaceMine();
    }    

    #endregion

    #region data access

    public HexGrid GetGrid()
    {
        return grid;
    }

    // return quantity of food
    public bool GetResourceAvailable(ResourceType type)
    {
        return villageResources[type] > 0;
    }

    public void ChangeResource(ResourceType type, int change)
    {
        villageResources[type] = Mathf.Clamp(villageResources[type] + change, 0, storageLimit - villageResources.Values.Sum());
        canvas.GetComponent<UpdateUI>().UpdateResource(type, villageResources[type]);

        if (type == ResourceType.Food)
        {
            grid.GetCampfireCell().GetStore(ResourceType.Food).UpdateObjects(villageResources[type]);
        }
    }

    //// decrement food
    //public void RemoveFood()
    //{
    //    food = Mathf.Clamp(--food, 0, 100);
    //    canvas.GetComponent<UpdateUI>().UpdateFood(food);
    //    grid.GetCampfireCell().store.UpdateObjects(food);
    //}

    //// increment food
    //public void AddFood(int num)
    //{
    //    food = Mathf.Clamp(food + num, 0, 100);
    //    canvas.GetComponent<UpdateUI>().UpdateFood(food);
    //    grid.GetCampfireCell().store.UpdateObjects(food); // update store objects
    //}

    public bool CheckSufficientResource(ResourceType type)
    {
        return villageResources[type] > 15 && villageResources[type] > currentPopulation * 5;
    }

    #endregion

    #region progress time

    public void NewDay()
    {
        if (villageResources[ResourceType.Food] >= foodForGrowth && currentPopulation < maxPopulation)
        {
            NewAgent();
        }

        if (CheckResourceSufficient(resourceForMine) && mineQuantity < 1)
        {
            mineQuantity++;
            RemoveUsedResource(resourceForMine);
            NewMine();
        }
        if (CheckResourceSufficient(resourceForFarm) && currentPopulation > farmQuantity * 10)
        {
            farmQuantity++;
            RemoveUsedResource(resourceForFarm);
            NewFarm();
        }
    }

    public bool CheckResourceSufficient(ResourcesForBuilding resourceNeeded)
    {
        if (resourceNeeded.requriedStone <= villageResources[ResourceType.Stone] && resourceNeeded.requriedWood <= villageResources[ResourceType.Wood])
        {
            return true;
        }

        return false;
    }

    public void RemoveUsedResource(ResourcesForBuilding resource)
    {
        villageResources[ResourceType.Stone] = Mathf.Clamp(villageResources[ResourceType.Stone] - resource.requriedStone, 0, storageLimit);
        canvas.GetComponent<UpdateUI>().UpdateResource(ResourceType.Stone, villageResources[ResourceType.Stone]);

        villageResources[ResourceType.Wood] = Mathf.Clamp(villageResources[ResourceType.Wood] - resource.requriedWood, 0, storageLimit);
        canvas.GetComponent<UpdateUI>().UpdateResource(ResourceType.Wood, villageResources[ResourceType.Wood]);
    }

    #endregion
}
