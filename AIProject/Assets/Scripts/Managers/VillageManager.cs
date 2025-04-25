using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime.Tree;
using UnityEngine;
using UnityEngine.TextCore.Text;
using UnityEngine.UI;

// class to store data relating to village and knowledge of villagers

public class VillageManager : MonoBehaviour
{
    // population and characters
    private List<Agent> agents = new();
    private List<GoapAgent> goapAgents = new();
    private int currentPopulation = 0;
    [SerializeField] private int maxPopulation = 10;
    [SerializeField] private Agent agentPrefab;
    [SerializeField] private GoapAgent goapAgentPrefab;
    [SerializeField] private BezierSpline splinePrefab;
    private HexCell taskAgentCell;

    // resources
    private Dictionary<ResourceType, int> villageResources;
    [SerializeField] private int foodForGrowth;
    private int farmQuantity = 0;
    private int mineQuantity = 0;
    private int houseQuantity = 0;
    private List<Land> houseList = new List<Land>();
    private int houseCapacity = 0;
    [SerializeField] private ResourcesForBuilding resourceForFarm;
    [SerializeField] private ResourcesForBuilding resourceForMine;
    [SerializeField] private ResourcesForBuilding resourceForHouse;
    [SerializeField] private ResourcesForBuilding resourceForHouseUpgrade;
    private readonly int storageLimit = 50;

    // UI
    [SerializeField] private GameObject UIPrefab;
    [SerializeField] private GameObject villageUI;

    // world
    private HexGrid grid;
    private HexCell campCell;

    //private BehaviourTreeVillage tree;

    #region setup

    // set up village manager and UI
    public void Initialise(GameObject villageInfoHolder)
    {
        villageResources = new Dictionary<ResourceType, int>()
        {
            {ResourceType.Wood, 0}, {ResourceType.Stone, 0}, {ResourceType.Food, 0}
        };

        foodForGrowth = 15;

        grid = FindObjectOfType<HexGrid>();

        campCell = grid.GetCampfireCell(this);

        villageUI = Instantiate(UIPrefab, Vector3.zero, Quaternion.identity);
        villageUI.transform.SetParent(villageInfoHolder.transform, false);
        LayoutRebuilder.ForceRebuildLayoutImmediate(villageInfoHolder.transform as RectTransform);
        villageUI.GetComponent<UpdateVillageUI>().Initialise(villageResources[ResourceType.Food], villageResources[ResourceType.Wood], villageResources[ResourceType.Stone], currentPopulation);

        foreach (ResourceType resourceType in villageResources.Keys)
        {
            campCell.GetStore(resourceType).Initialise();
            campCell.GetStore(resourceType).UpdateObjects(villageResources[resourceType]);
        }

        goapAgents = FindObjectsOfType<GoapAgent>().ToList();
        foreach (GoapAgent agent in goapAgents)
        {
            if(agent.villageManager == null)
            {
                agent.villageManager = this;
            }
        }

        NewGoapAgent().roles.Add(Roles.CollectFood);
        NewGoapAgent().roles.Add(Roles.CollectWood);
        NewGoapAgent().roles.Add(Roles.CollectStone);
        //NewGoapAgent();
        //NewAgent();
        //NewAgent();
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
        currentPopulation = agents.Count() + goapAgents.Count();
        newAgent.name = "Agent" + agents.Count;
        newSpline.name = newAgent.name + "Spline";
        villageUI.GetComponent<UpdateVillageUI>().UpdatePopulation(currentPopulation);
    }
    
    // create new goap agent
    public GoapAgent NewGoapAgent()
    {
        GoapAgent newAgent = Instantiate<GoapAgent>(goapAgentPrefab, grid.GetRandomNavigable().transform.position, Quaternion.identity, null);
        BezierSpline newSpline = Instantiate<BezierSpline>(splinePrefab, grid.transform);
        newAgent.Initialise(this, newSpline);

        goapAgents.Add(newAgent);
        currentPopulation = agents.Count() + goapAgents.Count();
        newAgent.name = "Agent" + agents.Count;
        newSpline.name = newAgent.name + "Spline";
        villageUI.GetComponent<UpdateVillageUI>().UpdatePopulation(currentPopulation);

        return newAgent;
    }

    public void AgentDeath(Agent agent)
    {
        agents.Remove(agent);
        currentPopulation = agents.Count() + goapAgents.Count();
        villageUI.GetComponent<UpdateVillageUI>().UpdatePopulation(currentPopulation);
    }
    
    public void AgentDeath(GoapAgent agent)
    {
        goapAgents.Remove(agent);
        currentPopulation = agents.Count() + goapAgents.Count();
        villageUI.GetComponent<UpdateVillageUI>().UpdatePopulation(currentPopulation);
    }

    #endregion

    #region building

    private void NewFarm()
    {
        grid.PlaceFarm(this);
    }

    private void NewMine()
    {
        grid.PlaceMine(this);
    }

    private void NewHouse()
    {
        houseList.Add(grid.PlaceHouse(this));
    }

    private void UpgradeHouse(Land house)
    {
        grid.UpgradeHouse(house);
    }

    #endregion

    #region data access

    public HexGrid GetGrid()
    {
        return grid;
    }

    public HexCell GetCampfire()
    {
        return campCell;
    }

    // return quantity of food
    public bool GetResourceStored(ResourceType type)
    {
        return villageResources[type] > 0;
    }

    public void ChangeResource(ResourceType type, int change)
    {
        villageResources[type] = Mathf.Clamp(villageResources[type] + change, 0, storageLimit - villageResources.Values.Sum());
        villageUI.GetComponent<UpdateVillageUI>().UpdateResource(type, villageResources[type]);

        if (type == ResourceType.Food)
        {
            campCell.GetStore(ResourceType.Food).UpdateObjects(villageResources[type]);
        }
    }

    public bool CheckSufficientResource(ResourceType type)
    {
        return villageResources[type] > 15 && villageResources[type] > currentPopulation * 5;
    }

    #endregion

    #region BT

    private void UpdateTree()
    {
        //if (tree == null)
        //{
        //    // define tree
        //    tree = new BehaviourTreeVillage(
        //        new SelectorNodeVillage( // root node
        //            new List<NodeVillage> {
        //                new SequenceNodeVillage( // handle freezing
        //                    new List<NodeVillage>()
        //                    {
        //                        new CheckFreezingNode(),
        //                        new GoToCampNode(),
        //                        new WaitUntilWarmNode()
        //                    }),
        //                new SequenceNodeVillage( // handle starvation
        //                    new List<NodeVillage>()
        //                    {
        //                        new CheckStarvingNode(),
        //                        new SetResourceFoodNode(),
        //                        new SelectorNodeVillage(
        //                                new List<NodeVillage>()
        //                                {
        //                                    new SequenceNodeVillage(
        //                                        new List<NodeVillage>
        //                                        {
        //                                            new CheckResourceAvailableNode(),
        //                                            new GoToCampNode(),
        //                                            new CheckResourceAvailableNode(),
        //                                            new EatNode()
        //                                        }),
        //                                    new SequenceNodeVillage(
        //                                        new List<NodeVillage>
        //                                        {
        //                                            new CheckResourceCollectableNode(),
        //                                            new GoToResoruceNode(),
        //                                            new CheckResourcePresentNode(),
        //                                            new CollectResourceNode(),
        //                                            new EatNode()
        //                                        })
        //                                })
        //                    }),
        //                new SequenceNodeVillage( // handle cold
        //                    new List<NodeVillage>()
        //                    {
        //                        new CheckColdNode(),
        //                        new GoToCampNode(),
        //                        new WaitUntilWarmNode()
        //                    }),
        //                new SequenceNodeVillage( // handle hungry
        //                    new List<NodeVillage>()
        //                    {
        //                        new CheckHungryNode(),
        //                        new SetResourceFoodNode(),
        //                        new SelectorNodeVillage(
        //                                new List<NodeVillage>()
        //                                {
        //                                    new SequenceNodeVillage(
        //                                        new List<NodeVillage>
        //                                        {
        //                                            new CheckResourceAvailableNode(),
        //                                            new GoToCampNode(),
        //                                            new CheckResourceAvailableNode(),
        //                                            new EatNode()
        //                                        }),
        //                                    new SequenceNodeVillage(
        //                                        new List<NodeVillage>
        //                                        {
        //                                            new CheckResourceCollectableNode(),
        //                                            new GoToResoruceNode(),
        //                                            new CheckResourcePresentNode(),
        //                                            new CollectResourceNode(),
        //                                            new EatNode()
        //                                        })
        //                                })
        //                    }),
        //                new SelectorNodeVillage( //fulfill role
        //                    new List<NodeVillage>()
        //                    {
        //                        new SequenceNodeVillage( // collect food
        //                            new List<NodeVillage>()
        //                            {
        //                                new CheckCollectFoodRoleNode(),
        //                                new SequenceNodeVillage(
        //                                    new List<NodeVillage>()
        //                                    {
        //                                        new SetResourceFoodNode(),
        //                                        new InverterNodeVillage(
        //                                            new CheckSufficientResourcedNode()),
        //                                        new CheckResourceCollectableNode(),
        //                                        new GoToResoruceNode(),
        //                                        new CheckResourcePresentNode(),
        //                                        new CollectResourceNode()
        //                                    })
        //                            }),
        //                        new SequenceNodeVillage( // collect wood
        //                            new List<NodeVillage>()
        //                            {
        //                                new CheckCollectWoodRoleNode(),
        //                                new SequenceNodeVillage(
        //                                    new List<NodeVillage>()
        //                                    {
        //                                        new SetResourceWoodNode(),
        //                                        new InverterNodeVillage(
        //                                            new CheckSufficientResourcedNode()),
        //                                        new CheckResourceCollectableNode(),
        //                                        new GoToResoruceNode(),
        //                                        new CheckResourcePresentNode(),
        //                                        new CollectResourceNode()
        //                                    })
        //                            }),
        //                        new SequenceNodeVillage( // collect stone
        //                            new List<NodeVillage>()
        //                            {
        //                                new CheckCollectStoneRoleNode(),
        //                                new SequenceNodeVillage(
        //                                    new List<NodeVillage>()
        //                                    {
        //                                        new SetResourceStoneNode(),
        //                                        new InverterNodeVillage(
        //                                            new CheckSufficientResourcedNode()),
        //                                        new CheckResourceCollectableNode(),
        //                                        new GoToResoruceNode(),
        //                                        new CheckResourcePresentNode(),
        //                                        new CollectResourceNode()
        //                                    })
        //                            })
        //                    }),
        //                new WanderNode() // default behavior
        //            })
        //        );
        //}

        //tree.Begin(this);
    }

    #endregion

    public Land GetRestPlace(HexCell currentCell)
    {
        if (houseList.Count == 0) return campCell as Land;

        taskAgentCell = currentCell;

        List<Land> sortedHouses = houseList;
        sortedHouses.Sort(CompareDistances);
        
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
        if (houseQuantity > 0 && CheckResourceSufficient(resourceForHouseUpgrade) && currentPopulation > houseCapacity)
        {
            foreach (Land house in houseList)
            {
                if (!house.IsHouseUpgraded())
                {
                    houseCapacity += 5;
                    RemoveUsedResource(resourceForHouseUpgrade);
                    UpgradeHouse(house);
                    break;
                }
            }
        }
        if (CheckResourceSufficient(resourceForHouse) && currentPopulation > houseCapacity)
        {
            houseCapacity += 5;
            houseQuantity++;
            RemoveUsedResource(resourceForHouse);
            NewHouse();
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
        villageUI.GetComponent<UpdateVillageUI>().UpdateResource(ResourceType.Stone, villageResources[ResourceType.Stone]);

        villageResources[ResourceType.Wood] = Mathf.Clamp(villageResources[ResourceType.Wood] - resource.requriedWood, 0, storageLimit);
        villageUI.GetComponent<UpdateVillageUI>().UpdateResource(ResourceType.Wood, villageResources[ResourceType.Wood]);
    }

    #endregion
}
