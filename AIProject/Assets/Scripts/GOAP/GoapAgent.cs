using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using static CollectStoneStrategy;

public class GoapAgent : MonoBehaviour
{
    //[Header("Sensors")]
    public Sensor exampleSensor;
    public VillageManager villageManager;

    //[Header("Known Info")]

    //[Header("Stats")]
    public AgentNeeds agentNeeds;

    CountdownTimer statsTimer;

    [Header("Pathfinding")]
    public AStarAgent aStarAgent;
    [SerializeField] private LayerMask groundLayer;

    AgentGoal lastGoal;
    public AgentGoal currentGoal;
    public ActionPlan actionPlan;
    public AgentAction currentAction;

    public Dictionary<string, AgentBelief> beliefs;
    public HashSet<AgentAction> actions;
    public HashSet<AgentGoal> goals;

    private HexCell ClosestStone => villageManager.GetGrid().FindClosestResource(GetCellAtLocation(this.transform.position), ResourceType.Stone, villageManager);
    private HexCell ClosestWood => villageManager.GetGrid().FindClosestResource(GetCellAtLocation(this.transform.position), ResourceType.Wood, villageManager);
    private HexCell ClosestFood => villageManager.GetGrid().FindClosestResource(GetCellAtLocation(this.transform.position), ResourceType.Food, villageManager);
    private HexCell ClosestRest => villageManager.GetRestPlace(GetCellAtLocation());
    private HexCell ClosestWarm => villageManager.GetGrid().GetCampfireCell(villageManager);


    IGoapPlanner gPlanner;

    public void OnEnable()
    {
        GameManager.OnGameStateChanged += (GameStateUpdate);
    }

    public void OnDisable()
    {
        GameManager.OnGameStateChanged -= (GameStateUpdate);
    }

    private void GameStateUpdate(GameState state)
    {
        switch (state)
        {
            case GameState.Initialise:
                Initialise(); break;
            default: break;
        }
    }


    private void Awake()
    {
        aStarAgent = GetComponent<AStarAgent>();
        gPlanner = new GoapPlanner();
    }

    private void Initialise()
    {
        SetupTimers();
        SetupBeliefs();
        SetupActions();
        SetupGoals();
    }

    private void SetupBeliefs()
    {
        beliefs = new Dictionary<string, AgentBelief>();
        BeliefFactory factory = new BeliefFactory(this, beliefs);

        factory.AddBelief("Nothing", () => false);

        factory.AddBelief("AgentIdle", () => aStarAgent.NavigationEmpty());
        factory.AddBelief("AgentMoving", () => !aStarAgent.NavigationEmpty());

        factory.AddBelief("AgentHungerLow", () => agentNeeds.Hunger < 30);
        factory.AddBelief("AgentHungerCritical", () => agentNeeds.Hunger < 15);
        factory.AddBelief("AgentSatiated", () => agentNeeds.Hunger >= 45);

        factory.AddBelief("AgentTempLow", () => agentNeeds.Temp < 20);
        factory.AddBelief("AgentTempCritical", () => agentNeeds.Temp < 12);
        factory.AddBelief("AgentWarm", () => agentNeeds.Temp >= 25);
        factory.AddBelief("AgentCanWarmHere", () => GetCellAtLocation().CanHeat());

        factory.AddBelief("AgentRestLow", () => agentNeeds.Rest < 30);
        factory.AddBelief("AgentRestCritical", () => agentNeeds.Rest < 15);
        factory.AddBelief("AgentRested", () => agentNeeds.Rest >= 45);
        factory.AddBelief("AgentCanRestHere", () => GetCellAtLocation().CanRest());

        factory.AddBelief("VillageHasFood", () => villageManager.GetResourceStored(ResourceType.Food));

        factory.AddLocationBelief("NearestFood", 100f, ClosestFood != null ? ClosestFood.transform : default);
        factory.AddLocationBelief("NearestWood", 100f, ClosestWood != null ? ClosestWood.transform : default);
        factory.AddLocationBelief("NearestStone", 100f, ClosestStone != null ? ClosestStone.transform : default);
        factory.AddLocationBelief("NearestRest", 100f, ClosestRest.transform);
        factory.AddLocationBelief("NearestWarm", 100f, ClosestWarm.transform);

        factory.AddBelief("AgentAtFood", () => GetCellAtLocation(this.transform.position).HasResource(ResourceType.Food));
        factory.AddBelief("AgentAtWood", () => GetCellAtLocation(this.transform.position).HasResource(ResourceType.Wood));
        factory.AddBelief("AgentAtStone", () => GetCellAtLocation(this.transform.position).HasResource(ResourceType.Stone));

        factory.AddBelief("SufficientWoodStored", () => villageManager.CheckSufficientResource(ResourceType.Wood));
        factory.AddBelief("SufficientFoodStored", () => villageManager.CheckSufficientResource(ResourceType.Food));
        factory.AddBelief("SufficientStoneStored", () => villageManager.CheckSufficientResource(ResourceType.Stone));
    }

    private void SetupActions()
    {
        actions = new HashSet<AgentAction>();

        actions.Add(new AgentAction.Builder("Relax")
            .WithStrategy(new IdleStrategy(5))
            .AddEffect(beliefs["Nothing"])
            .Build());

        actions.Add(new AgentAction.Builder("Wander")
            .WithStrategy(new WanderStrategy(this))
            .AddEffect(beliefs["AgentMoving"])
            .Build());
        
        actions.Add(new AgentAction.Builder("Move To Food")
            .WithStrategy(new GoToResourceStrategy(this, ResourceType.Food))
            .AddPrecondition(beliefs["NearestFood"])
            .AddEffect(beliefs["AgentAtFood"])
            .Build());
        
        actions.Add(new AgentAction.Builder("Move To Wood")
            .WithStrategy(new GoToResourceStrategy(this, ResourceType.Wood))
            .AddPrecondition(beliefs["NearestWood"])
            .AddEffect(beliefs["AgentAtWood"])
            .Build());
        
        actions.Add(new AgentAction.Builder("Move To Stone")
            .WithStrategy(new GoToResourceStrategy(this, ResourceType.Stone))
            .AddPrecondition(beliefs["NearestStone"])
            .AddEffect(beliefs["AgentAtStone"])
            .Build());
                
        actions.Add(new AgentAction.Builder("Move To Rest")
            .WithStrategy(new GoToStrategy(this, ClosestRest))
            .AddPrecondition(beliefs["NearestRest"])
            .AddEffect(beliefs["AgentCanRestHere"])
            .Build());
                
        actions.Add(new AgentAction.Builder("Move To Warm")
            .WithStrategy(new GoToStrategy(this, ClosestWarm))
            .AddPrecondition(beliefs["NearestWarm"])
            .AddEffect(beliefs["AgentCanWarmHere"])
            .Build());

        actions.Add(new AgentAction.Builder("Eat")
            .WithStrategy(new EatStrategy(5, this)) // could implement as a command (command strategy)
            .AddPrecondition(beliefs["AgentAtFood"])
            .AddEffect(beliefs["AgentSatiated"])
            .Build());
        
        actions.Add(new AgentAction.Builder("Warm Up")
            .WithStrategy(new WarmUpStrategy(1, this))
            .AddPrecondition(beliefs["AgentCanWarmHere"])
            .AddEffect(beliefs["AgentWarm"])
            .Build());
        
        actions.Add(new AgentAction.Builder("Rest")
            .WithStrategy(new RestStrategy(1, this))
            .AddPrecondition(beliefs["AgentCanRestHere"])
            .AddEffect(beliefs["AgentRested"])
            .Build());

        actions.Add(new AgentAction.Builder("Collect Food")
            .WithStrategy(new CollectFoodStrategy(1, this))
            .AddPrecondition(beliefs["AgentAtFood"])
            .AddEffect(beliefs["SufficientFoodStored"])
            .Build());

        actions.Add(new AgentAction.Builder("Collect Wood")
            .WithStrategy(new CollectWoodStrategy(1, this))
            .AddPrecondition(beliefs["AgentAtWood"])
            .AddEffect(beliefs["SufficientWoodStored"])
            .Build());

        actions.Add(new AgentAction.Builder("Collect Stone")
            .WithStrategy(new CollectStoneStrategy(1, this))
            .AddPrecondition(beliefs["AgentAtStone"])
            .AddEffect(beliefs["SufficientStoneStored"])
            .Build());
    }

    private void SetupGoals()
    {
        goals = new HashSet<AgentGoal>();

        goals.Add(new AgentGoal.Builder("Keep Up Hunger")
            .WithPriority(3)
            .WithDesiredEffect(beliefs["AgentSatiated"])
            .Build());

        goals.Add(new AgentGoal.Builder("Keep Up Temperature")
            .WithPriority(3)
            .WithDesiredEffect(beliefs["AgentWarm"])
            .Build());

        goals.Add(new AgentGoal.Builder("Keep Up Rest")
            .WithPriority(3)
            .WithDesiredEffect(beliefs["AgentRested"])
            .Build());

        goals.Add(new AgentGoal.Builder("Collect Wood")
            .WithPriority(2)
            .WithDesiredEffect(beliefs["SufficientWoodStored"])
            .Build());
        
        goals.Add(new AgentGoal.Builder("Collect Stone")
            .WithPriority(2)
            .WithDesiredEffect(beliefs["SufficientStoneStored"])
            .Build());
        
        goals.Add(new AgentGoal.Builder("Collect Food")
            .WithPriority(2)
            .WithDesiredEffect(beliefs["SufficientFoodStored"])
            .Build());

        goals.Add(new AgentGoal.Builder("Chill Out")
            .WithPriority(1)
            .WithDesiredEffect(beliefs["Nothing"])
            .Build());

        goals.Add(new AgentGoal.Builder("Wander")
            .WithPriority(1)
            .WithDesiredEffect(beliefs["AgentMoving"])
            .Build());
    }

    private void SetupTimers()
    {
        statsTimer = new CountdownTimer(2f);
        statsTimer.OnTimerStop += () =>
        {
            UpdateStats();
            statsTimer.Start();
        };
        statsTimer.Start();
    }

    void UpdateStats()
    {
        if (beliefs["AgentCanWarmHere"].Evaluate())
        {
            agentNeeds.ChangeTemp(2);
        }
        else
        {
            agentNeeds.ChangeTemp();
        }
        agentNeeds.ChangeHunger();
        agentNeeds.ChangeRest();

        if (agentNeeds.Hunger <= 0 || agentNeeds.Temp <= 0)
        {
            Debug.Log(gameObject.name + " died.");
            villageManager.AgentDeath(this);
            Destroy(aStarAgent.GetSpline().gameObject);
            Destroy(gameObject);
        }
    }

    bool InRangeOf(Vector3 pos, float range) => Vector3.Distance(transform.position, pos) < range;

    void HandleTargetChanged()
    {
        Debug.Log("Target changed, clearing current action and goal");

        // forcing planner to re-evaluate
        currentAction = null;
        currentGoal = null;
    }

    private void Update()
    {
        statsTimer.Tick();


        if (currentAction == null)
        {
            Debug.Log("Calculating potential new plan");
            CalculatePlan();

            if (actionPlan != null && actionPlan.Actions.Count > 0)
            {
                aStarAgent.ResetPathfinding();

                currentGoal = actionPlan.AgentGoal;
                Debug.Log($"Goal: {currentGoal.Name} with {actionPlan.Actions.Count} actions in plan");
                currentAction = actionPlan.Actions.Pop();
                Debug.Log($"Popped action: {currentAction.Name}");

                // verify preconditions
                if (currentAction.Preconditions.All(b => b.Evaluate()))
                {
                    currentAction.Start();
                }
                else
                {
                    Debug.Log("Preconditions not met, clearing current action and goal");
                    currentAction = null;
                    lastGoal = currentGoal;
                    currentGoal = null;
                }
            }
        }

        if (actionPlan != null && currentAction != null)
        {
            currentAction.Update();

            if (currentAction.Complete)
            {
                Debug.Log($"{currentAction.Name} complete");
                currentAction.Stop();
                currentAction = null;

                if (actionPlan.Actions.Count == 0)
                {
                    Debug.Log("Plan complete");
                    lastGoal = currentGoal;
                    currentGoal = null;
                }
            }
        }
    }

    void CalculatePlan()
    {
        float prioritLevel = currentGoal?.Priority ?? 0;

        HashSet<AgentGoal> goalsToCheck = goals;

        if (currentGoal != null)
        {
            Debug.Log("Current goal exists, checking goals with higher priority");
            goalsToCheck = new HashSet<AgentGoal>(goals.Where(g => g.Priority > prioritLevel));
        }

        ActionPlan potentialPlan = gPlanner.Plan(this, goalsToCheck, lastGoal);
        if (potentialPlan != null)
        {
            actionPlan = potentialPlan;
        }
    }

    #region location

    // return cell at a given location
    public HexCell GetCellAtLocation(Vector3 location)
    {
        // added allowence to start position as was too close to detect
        if (Physics.Linecast(location + (Vector3.up * 0.5f), location - Vector3.up, out RaycastHit hitInfo, groundLayer))
        {
            hitInfo.collider.gameObject.TryGetComponent<HexCell>(out HexCell cell);
            return cell;
        }

        return null;
    }
    public HexCell GetCellAtLocation()
    {
        // added allowence to start position as was too close to detect
        if (Physics.Linecast(transform.position + (Vector3.up * 0.5f), transform.position - Vector3.up, out RaycastHit hitInfo, groundLayer))
        {
            hitInfo.collider.gameObject.TryGetComponent<HexCell>(out HexCell cell);
            return cell;
        }

        return null;
    }
    #endregion
}
