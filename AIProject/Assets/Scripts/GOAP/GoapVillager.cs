using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using static CollectStoneStrategy;

public class GoapVillager : GoapAgent
{
    public AgentNeeds agentNeeds;
    [SerializeField] private TaskDisplay taskDisplay;

    [Header("Pathfinding")]
    public AStarAgent aStarAgent;
    [SerializeField] private LayerMask groundLayer;

    [Header("Animation")]
    public Animator animator;
    public AnimationState animState = AnimationState.Standing;


    // Agent Knowledge

    public HexCell assignedRest;
    private HexCell cachedWarm;

    public UnityEvent OnRoleComplete;

    protected override void Awake()
    {
        base.Awake();

        aStarAgent = GetComponent<AStarAgent>();
        agentNeeds = GetComponent<AgentNeeds>();
        animator = GetComponent<Animator>();
    }

    public override void Initialise(VillageManager villageManager, BezierSpline spline)
    {
        this.villageManager = villageManager;
        assignedRest = villageManager.GetCampfire();

        gameObject.name = gameObject.name + " of " + villageManager.Colour + " Village";

        foreach (ObjectColour colourObject in GetComponentsInChildren<ObjectColour>())
        {
            colourObject.Intialise(villageManager.Colour);
        }

        aStarAgent.Initialise(spline);

        base.Initialise();
    }

    protected override void Update()
    {
        base.Update();

        if (taskUpdated == true && currentGoal != null && currentAction != null)
        {
            taskDisplay.UpdateTask(currentGoal.Name + " - " + currentAction.Name);
        }
    }

    protected override BeliefFactory SetupBeliefs()
    {
        BeliefFactory factory = base.SetupBeliefs();

        factory.AddBelief("Nothing", () => false);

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
        factory.AddBelief("AgentCanWarmHere", () => GetCellAtLocation().CanHeat()); // concern

        factory.AddBelief("AgentRestLow", () => agentNeeds.Rest < 25);
        factory.AddBelief("AgentRestNotFull", () => agentNeeds.Rest < 50);
        factory.AddBelief("AgentRestCritical", () => agentNeeds.Rest < 5);
        factory.AddBelief("AgentRested", () => agentNeeds.Rest >= 50);
        factory.AddBelief("AgentRestStable", () => agentNeeds.Rest >= 20);
        factory.AddBelief("AgentCanRestHere", () => GetCellAtLocation() == assignedRest); // concern

        factory.AddBelief("VillageHasFood", () => villageManager.GetResourceStored(ResourceType.Food)); // concern
        factory.AddBelief("VillageHasNoFood", () => !villageManager.GetResourceStored(ResourceType.Food)); // concern

        factory.AddLocationBelief("NearestRest", 1000f, assignedRest.transform);
        factory.AddLocationBelief("NearestWarm", 100f, cachedWarm.transform);

        factory.AddBelief("AgentAtFood", () => GetCellAtLocation().HasResource(ResourceType.Food) && GetCellAtLocation() != villageManager.GetCampfire()); // concern
        factory.AddBelief("AgentAtFoodStore", () => GetCellAtLocation() == villageManager.GetCampfire()); // concern
        factory.AddBelief("AgentAtWood", () => GetCellAtLocation().HasResource(ResourceType.Wood)); // concern
        factory.AddBelief("AgentAtStone", () => GetCellAtLocation().HasResource(ResourceType.Stone)); // concern

        factory.AddBelief("SufficientWoodStored", () => villageManager.CheckSufficientResource(ResourceType.Wood));
        factory.AddBelief("SufficientFoodStored", () => villageManager.CheckSufficientResource(ResourceType.Food));
        factory.AddBelief("SufficientStoneStored", () => villageManager.CheckSufficientResource(ResourceType.Stone));

        return null;
    }

    protected override void SetupActions()
    {
        base.SetupActions();

        actions.Add(new AgentAction.Builder("Relax")
            .WithStrategy(new IdleStrategy(3))
            .AddPrecondition(beliefs["AgentSitting"])
            .AddEffect(beliefs["Nothing"])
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
            .WithStrategy(new GoToStrategy(this, assignedRest))
            .AddPrecondition(beliefs["AgentStanding"])
            //.AddPrecondition(beliefs["NearestRest"])
            .AddEffect(beliefs["AgentCanRestHere"])
            .Build());

        actions.Add(new AgentAction.Builder("Move To Warm")
            .WithStrategy(new GoToStrategy(this, cachedWarm))
            .AddPrecondition(beliefs["AgentStanding"])
            //.AddPrecondition(beliefs["NearestWarm"])
            .AddEffect(beliefs["AgentCanWarmHere"])
            .Build());

        actions.Add(new AgentAction.Builder("Eat from Store")
            .WithStrategy(new EatStrategy(3, this))
            .WithCost(0.9f)
            .AddPrecondition(beliefs["VillageHasFood"])
            .AddPrecondition(beliefs["AgentHungerLow"])
            .AddPrecondition(beliefs["AgentAtFoodStore"])
            .AddPrecondition(beliefs["AgentSitting"])
            .AddEffect(beliefs["AgentSatiated"])
            .Build());

        actions.Add(new AgentAction.Builder("Eat")
            .WithStrategy(new EatStrategy(3, this))
            .AddPrecondition(beliefs["AgentHungerLow"])
            .AddPrecondition(beliefs["VillageHasNoFood"])
            .AddPrecondition(beliefs["AgentAtFood"])
            .AddPrecondition(beliefs["AgentSitting"])
            .AddEffect(beliefs["AgentSatiated"])
            .Build());

        actions.Add(new AgentAction.Builder("Warm Up")
            .WithStrategy(new WarmUpStrategy(2, this))
            .AddPrecondition(beliefs["AgentTempLow"])
            .AddPrecondition(beliefs["AgentCanWarmHere"])
            .AddEffect(beliefs["AgentWarm"])
            .Build());

        actions.Add(new AgentAction.Builder("Sleep")
            .WithStrategy(new RestStrategy(3, this))
            .AddPrecondition(beliefs["IsNight"])
            .AddPrecondition(beliefs["AgentCanRestHere"])
            .AddPrecondition(beliefs["AgentLying"])
            .AddEffect(beliefs["AgentRested"])
            .Build());

        actions.Add(new AgentAction.Builder("Eat from Store (Near Starvation)")
            .WithStrategy(new EatStrategy(3, this))
            .WithCost(0.9f)
            .AddPrecondition(beliefs["AgentHungerCritical"])
            .AddPrecondition(beliefs["VillageHasFood"])
            .AddPrecondition(beliefs["AgentAtFoodStore"])
            .AddPrecondition(beliefs["AgentSitting"])
            .AddEffect(beliefs["AgentHungerStable"])
            .Build());

        actions.Add(new AgentAction.Builder("Eat (Near Starvation)")
            .WithStrategy(new EatStrategy(3, this))
            .AddPrecondition(beliefs["AgentHungerCritical"])
            .AddPrecondition(beliefs["VillageHasNoFood"])
            .AddPrecondition(beliefs["AgentAtFood"])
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
            .WithStrategy(new RestStrategy(3, this))
            .AddPrecondition(beliefs["AgentRestCritical"])
            .AddPrecondition(beliefs["AgentLying"])
            .AddEffect(beliefs["AgentRestStable"])
            .Build());

        actions.Add(new AgentAction.Builder("Collect Food")
            .WithStrategy(new CollectFoodStrategy(1, this))
            .AddPrecondition(beliefs["AgentStanding"])
            .AddPrecondition(beliefs["HasCollectFoodRole"])
            .AddPrecondition(beliefs["AgentAtFood"])
            .AddEffect(beliefs["SufficientFoodStored"])
            .Build());

        actions.Add(new AgentAction.Builder("Collect Wood")
            .WithStrategy(new CollectWoodStrategy(1, this))
            .AddPrecondition(beliefs["AgentStanding"])
            .AddPrecondition(beliefs["HasCollectWoodRole"])
            .AddPrecondition(beliefs["AgentAtWood"])
            .AddEffect(beliefs["SufficientWoodStored"])
            .Build());

        actions.Add(new AgentAction.Builder("Collect Stone")
            .WithStrategy(new CollectStoneStrategy(1, this))
            .AddPrecondition(beliefs["AgentStanding"])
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

    protected override void SetupGoals()
    {
        base.SetupGoals();

        goals.Add(new AgentGoal.Builder("Handle Critical Temp")
            .WithPriority(5)
            .WithPrecondition(beliefs["AgentTempCritical"])
            .WithDesiredEffect(beliefs["AgentTempStable"])
            .Build());

        goals.Add(new AgentGoal.Builder("Handle Critical Rest")
            .WithPriority(5)
            .WithPrecondition(beliefs["AgentRestCritical"])
            .WithDesiredEffect(beliefs["AgentRestStable"])
            .Build());

        goals.Add(new AgentGoal.Builder("Handle Critical Hunger")
            .WithPriority(5)
            .WithPrecondition(beliefs["AgentHungerCritical"])
            .WithDesiredEffect(beliefs["AgentHungerStable"])
            .Build());

        goals.Add(new AgentGoal.Builder("Rest At Night")
            .WithPriority(4)
            .WithPrecondition(beliefs["IsNight"])
            .WithDesiredEffect(beliefs["AgentRested"])
            .Build());

        goals.Add(new AgentGoal.Builder("Keep Up Temperature")
            .WithPriority(3)
            .WithPrecondition(beliefs["IsDay"])
            .WithDesiredEffect(beliefs["AgentWarm"])
            .Build());

        goals.Add(new AgentGoal.Builder("Keep Up Rest")
            .WithPriority(3)
            .WithPrecondition(beliefs["IsDay"])
            .WithDesiredEffect(beliefs["AgentRested"])
            .Build());

        goals.Add(new AgentGoal.Builder("Keep Up Hunger")
            .WithPriority(3)
            .WithPrecondition(beliefs["IsDay"])
            .WithDesiredEffect(beliefs["AgentSatiated"])
            .Build());

        goals.Add(new AgentGoal.Builder("Collect Wood")
            .WithPriority(2)
            .WithPrecondition(beliefs["IsDay"])
            .WithDesiredEffect(beliefs["SufficientWoodStored"])
            .Build());

        goals.Add(new AgentGoal.Builder("Collect Stone")
            .WithPriority(2)
            .WithPrecondition(beliefs["IsDay"])
            .WithDesiredEffect(beliefs["SufficientStoneStored"])
            .Build());

        goals.Add(new AgentGoal.Builder("Collect Food")
            .WithPriority(2)
            .WithPrecondition(beliefs["IsDay"])
            .WithDesiredEffect(beliefs["SufficientFoodStored"])
            .Build());

        //goals.Add(new AgentGoal.Builder("Chill Out")
        //    .WithPriority(1)
        //    .WithPrecondition(beliefs["IsDay"])
        //    .WithDesiredEffect(beliefs["Nothing"])
        //    .Build());

        //goals.Add(new AgentGoal.Builder("Wander")
        //    .WithPriority(1)
        //    .WithDesiredEffect(beliefs["AgentMoving"])
        //    .Build());
    }

    protected override void UpdateStats()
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

    protected override void ResetPathfinding()
    {
        aStarAgent.ResetPathfinding();
    }

    #region location

    public override void UpdateLocationKnowledge()
    {
        base.UpdateLocationKnowledge();

        cachedWarm = villageManager.GetCampfire();
    }

    // return cell at a given location
    public HexCell GetCellAt(Vector3 location)
    {
        // added allowence to start position as was too close to detect
        if (Physics.Linecast(location + (Vector3.up * 0.5f), location - Vector3.up, out RaycastHit hitInfo, groundLayer))
        {
            hitInfo.collider.gameObject.TryGetComponent<HexCell>(out HexCell cell);
            return cell;
        }

        return null;
    }

    public override HexCell GetCellAtLocation()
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

    public void AssignRestPlace(HexCell restPlace)
    {
        assignedRest = restPlace;
    }

    public void UnassignRestPlace()
    {
        assignedRest = villageManager.GetCampfire();
    }
}

public enum AnimationState
{
    Standing,
    Sitting,
    Lying
}
