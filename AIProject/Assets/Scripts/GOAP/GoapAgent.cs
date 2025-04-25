using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem.EnhancedTouch;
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
    public bool relaxed = false;

    CountdownTimer statsTimer;

    [Header("Pathfinding")]
    public AStarAgent aStarAgent;
    [SerializeField] private LayerMask groundLayer;

    [Header("Animation")]
    public Animator animator;
    public AnimationState animState = AnimationState.Standing;

    AgentGoal lastGoal;
    public AgentGoal currentGoal;
    public ActionPlan actionPlan;
    public AgentAction currentAction;

    public Dictionary<string, AgentBelief> beliefs;
    public HashSet<AgentAction> actions;
    public HashSet<AgentGoal> goals;

    public HashSet<Roles> roles = new HashSet<Roles>();

    private HexCell ClosestRest => villageManager.GetRestPlace(GetCellAtLocation());
    private HexCell ClosestWarm => villageManager.GetCampfire();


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
            default: break;
        }
    }


    private void Awake()
    {
        aStarAgent = GetComponent<AStarAgent>();
        gPlanner = new GoapPlanner();
    }

    public void Initialise(VillageManager villageManager, BezierSpline spline)
    {
        this.villageManager = villageManager;
        aStarAgent.Initialise(spline);

        SetupTimers();
        SetupBeliefs();
        SetupActions();
        SetupGoals();
    }

    private void SetupBeliefs()
    {
        beliefs = new Dictionary<string, AgentBelief>();
        BeliefFactory factory = new BeliefFactory(this, beliefs);

        factory.AddBelief("Relaxed", () => relaxed);

        factory.AddBelief("HasCollectFoodRole", () => roles.Contains(Roles.CollectFood));
        factory.AddBelief("HasCollectWoodRole", () => roles.Contains(Roles.CollectWood));
        factory.AddBelief("HasCollectStoneRole", () => roles.Contains(Roles.CollectStone));

        factory.AddBelief("AgentIdle", () => aStarAgent.NavigationEmpty());
        factory.AddBelief("AgentMoving", () => !aStarAgent.NavigationEmpty());
        factory.AddBelief("AgentSitting", () => animState == AnimationState.Sitting);
        factory.AddBelief("AgentLying", () => animState == AnimationState.Lying);
        factory.AddBelief("AgentStanding", () => animState == AnimationState.Standing);

        factory.AddBelief("AgentHungerLow", () => agentNeeds.Hunger < 30);
        factory.AddBelief("AgentHungerCritical", () => agentNeeds.Hunger < 15);
        factory.AddBelief("AgentSatiated", () => agentNeeds.Hunger >= 45);
        factory.AddBelief("AgentHungerStable", () => agentNeeds.Hunger >= 25);

        factory.AddBelief("AgentTempLow", () => agentNeeds.Temp < 25);
        factory.AddBelief("AgentTempCritical", () => agentNeeds.Temp < 12);
        factory.AddBelief("AgentWarm", () => agentNeeds.Temp >= 35);
        factory.AddBelief("AgentTempStable", () => agentNeeds.Temp >= 20);
        factory.AddBelief("AgentCanWarmHere", () => GetCellAtLocation().CanHeat());

        factory.AddBelief("AgentRestLow", () => agentNeeds.Rest < 30);
        factory.AddBelief("AgentRestCritical", () => agentNeeds.Rest < 5);
        factory.AddBelief("AgentRested", () => agentNeeds.Rest >= 45);
        factory.AddBelief("AgentRestStable", () => agentNeeds.Rest >= 20);
        factory.AddBelief("AgentCanRestHere", () => GetCellAtLocation().CanRest());

        factory.AddBelief("VillageHasFood", () => villageManager.GetResourceStored(ResourceType.Food));

        factory.AddBelief("FoodCollectable", () => villageManager.GetGrid().FindClosestResource(GetCellAtLocation(), ResourceType.Food, villageManager) != null);
        factory.AddBelief("WoodCollectable", () => villageManager.GetGrid().FindClosestResource(GetCellAtLocation(), ResourceType.Wood, villageManager) != null);
        factory.AddBelief("StoneCollectable", () => villageManager.GetGrid().FindClosestResource(GetCellAtLocation(), ResourceType.Stone, villageManager) != null);

        factory.AddLocationBelief("NearestRest", 100f, ClosestRest.transform);
        factory.AddLocationBelief("NearestWarm", 100f, ClosestWarm.transform);

        factory.AddBelief("AgentAtFood", () => GetCellAtLocation(this.transform.position).HasResource(ResourceType.Food));
        factory.AddBelief("AgentAtFoodStore", () => GetCellAtLocation(this.transform.position) == villageManager.GetCampfire());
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
            .WithStrategy(new IdleStrategy(5, this))
            .AddPrecondition(beliefs["AgentSitting"])
            .AddEffect(beliefs["Relaxed"])
            .Build());

        actions.Add(new AgentAction.Builder("Wander")
            .WithStrategy(new WanderStrategy(this))
            .AddPrecondition(beliefs["AgentStanding"])
            .AddEffect(beliefs["AgentMoving"])
            .Build());

        actions.Add(new AgentAction.Builder("Move To Food Store")
            .WithStrategy(new GoToResourceStrategy(this, ResourceType.Food))
            .AddPrecondition(beliefs["AgentStanding"])
            .AddPrecondition(beliefs["VillageHasFood"])
            .AddEffect(beliefs["AgentAtFoodStore"])
            .Build());

        actions.Add(new AgentAction.Builder("Move To Food")
            .WithStrategy(new GoToResourceStrategy(this, ResourceType.Food))
            .AddPrecondition(beliefs["AgentStanding"])
            .AddPrecondition(beliefs["FoodCollectable"])
            .AddEffect(beliefs["AgentAtFood"])
            .Build());

        actions.Add(new AgentAction.Builder("Move To Wood")
            .WithStrategy(new GoToResourceStrategy(this, ResourceType.Wood))
            .AddPrecondition(beliefs["AgentStanding"])
            .AddPrecondition(beliefs["WoodCollectable"])
            .AddEffect(beliefs["AgentAtWood"])
            .Build());

        actions.Add(new AgentAction.Builder("Move To Stone")
            .WithStrategy(new GoToResourceStrategy(this, ResourceType.Stone))
            .AddPrecondition(beliefs["AgentStanding"])
            .AddPrecondition(beliefs["StoneCollectable"])
            .AddEffect(beliefs["AgentAtStone"])
            .Build());

        actions.Add(new AgentAction.Builder("Move To Rest")
            .WithStrategy(new GoToStrategy(this, ClosestRest))
            .AddPrecondition(beliefs["AgentStanding"])
            .AddPrecondition(beliefs["NearestRest"])
            .AddEffect(beliefs["AgentCanRestHere"])
            .Build());

        actions.Add(new AgentAction.Builder("Move To Warm")
            .WithStrategy(new GoToStrategy(this, ClosestWarm))
            .AddPrecondition(beliefs["AgentStanding"])
            .AddPrecondition(beliefs["NearestWarm"])
            .AddEffect(beliefs["AgentCanWarmHere"])
            .Build());

        actions.Add(new AgentAction.Builder("Eat")
            .WithStrategy(new EatStrategy(5, this))
            .AddPrecondition(beliefs["AgentHungerLow"])
            .AddPrecondition(beliefs["AgentAtFood"])
            .AddPrecondition(beliefs["AgentSitting"])
            .AddEffect(beliefs["AgentSatiated"])
            .Build());

        actions.Add(new AgentAction.Builder("Eat from Store")
            .WithStrategy(new EatStrategy(5, this))
            .AddPrecondition(beliefs["VillageHasFood"])
            .AddPrecondition(beliefs["AgentHungerLow"])
            .AddPrecondition(beliefs["AgentAtFoodStore"])
            .AddPrecondition(beliefs["AgentSitting"])
            .AddEffect(beliefs["AgentSatiated"])
            .Build());

        actions.Add(new AgentAction.Builder("Warm Up")
            .WithStrategy(new WarmUpStrategy(1, this))
            .AddPrecondition(beliefs["AgentTempLow"])
            .AddPrecondition(beliefs["AgentCanWarmHere"])
            .AddEffect(beliefs["AgentWarm"])
            .Build());

        actions.Add(new AgentAction.Builder("Rest")
            .WithStrategy(new RestStrategy(1, this))
            .AddPrecondition(beliefs["AgentRestLow"])
            .AddPrecondition(beliefs["AgentCanRestHere"])
            .AddPrecondition(beliefs["AgentLying"])
            .AddEffect(beliefs["AgentRested"])
            .Build());

        actions.Add(new AgentAction.Builder("Eat (Near Starvation)")
            .WithStrategy(new EatStrategy(5, this))
            .AddPrecondition(beliefs["AgentHungerCritical"])
            .AddPrecondition(beliefs["AgentAtFood"])
            .AddPrecondition(beliefs["AgentSitting"])
            .AddEffect(beliefs["AgentHungerStable"])
            .Build());

        actions.Add(new AgentAction.Builder("Eat from Store (Near Starvation)")
            .WithStrategy(new EatStrategy(5, this)) 
            .AddPrecondition(beliefs["AgentHungerCritical"])
            .AddPrecondition(beliefs["VillageHasFood"])
            .AddPrecondition(beliefs["AgentAtFoodStore"])
            .AddPrecondition(beliefs["AgentSitting"])
            .AddEffect(beliefs["AgentHungerStable"])
            .Build());

        actions.Add(new AgentAction.Builder("Defrost")
            .WithStrategy(new WarmUpStrategy(1, this))
            .AddPrecondition(beliefs["AgentTempCritical"])
            .AddPrecondition(beliefs["AgentCanWarmHere"])
            .AddEffect(beliefs["AgentTempStable"])
            .Build());

        actions.Add(new AgentAction.Builder("Pass Out")
            .WithStrategy(new RestStrategy(1, this))
            .AddPrecondition(beliefs["AgentRestCritical"])
            .AddPrecondition(beliefs["AgentCanRestHere"])
            .AddPrecondition(beliefs["AgentLying"])
            .AddEffect(beliefs["AgentRestStable"])
            .Build());

        actions.Add(new AgentAction.Builder("Collect Food")
            .WithStrategy(new CollectFoodStrategy(1, this))
            .AddPrecondition(beliefs["HasCollectFoodRole"])
            .AddPrecondition(beliefs["AgentAtFood"])
            .AddEffect(beliefs["SufficientFoodStored"])
            .Build());

        actions.Add(new AgentAction.Builder("Collect Wood")
            .WithStrategy(new CollectWoodStrategy(1, this))
            .AddPrecondition(beliefs["HasCollectWoodRole"])
            .AddPrecondition(beliefs["AgentAtWood"])
            .AddEffect(beliefs["SufficientWoodStored"])
            .Build());

        actions.Add(new AgentAction.Builder("Collect Stone")
            .WithStrategy(new CollectStoneStrategy(1, this))
            .AddPrecondition(beliefs["HasCollectStoneRole"])
            .AddPrecondition(beliefs["AgentAtStone"])
            .AddEffect(beliefs["SufficientStoneStored"])
            .Build());

        actions.Add(new AgentAction.Builder("Sit Down")
            .WithStrategy(new SitDownStrategy(1.5f, this))
            .AddPrecondition(beliefs["AgentStanding"])
            .AddEffect(beliefs["AgentSitting"])
            .Build());

        actions.Add(new AgentAction.Builder("Lie Down")
            .WithStrategy(new LieDownStrategy(1.5f, this))
            .AddPrecondition(beliefs["AgentStanding"])
            .AddEffect(beliefs["AgentLying"])
            .Build());

        actions.Add(new AgentAction.Builder("Standing Up")
            .WithStrategy(new StandUpStrategy(1.5f, this))
            .AddEffect(beliefs["AgentStanding"])
            .Build());
    }

    private void SetupGoals()
    {
        goals = new HashSet<AgentGoal>();


        //goals.Add(new AgentGoal.Builder("Satify Needs")
        //    .WithPriority(3)
        //    .WithDesiredEffect(beliefs["AgentSatiated"])
        //    .WithDesiredEffect(beliefs["AgentWarm"])
        //    .WithDesiredEffect(beliefs["AgentRested"])
        //    .Build());

        goals.Add(new AgentGoal.Builder("Handle Critical Temp")
            .WithPriority(4)
            .WithDesiredEffect(beliefs["AgentTempStable"])
            .Build());

        goals.Add(new AgentGoal.Builder("Handle Critical Rest")
            .WithPriority(4)
            .WithDesiredEffect(beliefs["AgentRestStable"])
            .Build());

        goals.Add(new AgentGoal.Builder("Handle Critical Hunger")
            .WithPriority(4)
            .WithDesiredEffect(beliefs["AgentHungerStable"])
            .Build());

        goals.Add(new AgentGoal.Builder("Keep Up Temperature")
            .WithPriority(3)
            .WithDesiredEffect(beliefs["AgentWarm"])
            .Build());

        goals.Add(new AgentGoal.Builder("Keep Up Rest")
            .WithPriority(3)
            .WithDesiredEffect(beliefs["AgentRested"])
            .Build());

        goals.Add(new AgentGoal.Builder("Keep Up Hunger")
            .WithPriority(3)
            .WithDesiredEffect(beliefs["AgentSatiated"])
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
            .WithDesiredEffect(beliefs["Relaxed"])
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
            StartCoroutine(HandleDeath());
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
                Debug.Log($"{currentAction.Name} complete - {name}");
                currentAction.Stop();
                currentAction = null;

                if (actionPlan.Actions.Count == 0)
                {
                    Debug.Log("Plan complete - {name}");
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

    IEnumerator HandleDeath()
    {
        animator.SetTrigger("Death");
        Debug.Log(gameObject.name + " died.");

        yield return new WaitForSeconds(2);

        villageManager.AgentDeath(this);
        Destroy(aStarAgent.GetSpline().gameObject);
        Destroy(gameObject);
    }
}

public enum AnimationState
{
    Standing,
    Sitting,
    Lying
}
