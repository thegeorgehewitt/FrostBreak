using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using static CollectStoneStrategy;

public abstract class GoapAgent : MonoBehaviour
{
    #region Debug
    public string currentGoalName;
    public string currentActionPlanLength;
    public string currentActionName;
    public bool debugEnabled;
    protected bool taskUpdated;
    #endregion

    public VillageManager villageManager;
    protected bool isNight;

    CountdownTimer statsTimer;
    CountdownTimer locationTimer;

    AgentGoal lastGoal;
    public AgentGoal currentGoal;
    public ActionPlan actionPlan;
    public AgentAction currentAction;

    public Dictionary<string, AgentBelief> beliefs;
    public HashSet<AgentAction> actions;
    public HashSet<AgentGoal> goals;

    private HexCell cachedClosestFood;
    private HexCell cachedClosestWood;
    private HexCell cachedClosestStone;

    public List<Roles> roles = new List<Roles>();


    private IGoapPlanner gPlanner;

    protected void OnEnable()
    {
        GameManager.OnGameStateChanged += (GameStateUpdate);
    }

    protected void OnDisable()
    {
        GameManager.OnGameStateChanged -= (GameStateUpdate);
    }

    protected void GameStateUpdate(GameState state)
    {
        switch (state)
        {
            case GameState.DayEnd:
                isNight = true;
                break;
            case GameState.DayStart:
                isNight = false;
                break;
            default: break;
        }
    }


    protected virtual void Awake()
    {
        gPlanner = new GoapPlanner();
    }

    public virtual void Initialise()
    {
        villageManager.OnLocationUpdated.AddListener(UpdateLocationKnowledge);
        UpdateLocationKnowledge();

        SetupTimers();
        SetupBeliefs();
        SetupActions();
        SetupGoals();
    }

    private void OnDestroy()
    {
        villageManager.OnLocationUpdated.RemoveListener(UpdateLocationKnowledge);
    }

    public virtual void Initialise(VillageManager villageManager, BezierSpline spline) { }
    public virtual void Initialise(VillageManager villageManager) { }

    protected virtual BeliefFactory SetupBeliefs()
    {
        beliefs = new Dictionary<string, AgentBelief>();
        BeliefFactory factory = new BeliefFactory(this, beliefs);

        factory.AddBelief("IsNight", () => isNight);
        factory.AddBelief("IsDay", () => !isNight);

        factory.AddBelief("FoodCollectable", () => cachedClosestFood != null);
        factory.AddBelief("WoodCollectable", () => cachedClosestWood != null);
        factory.AddBelief("StoneCollectable", () => cachedClosestStone != null);

        return factory;
    }

    protected virtual void SetupActions()
    {
        actions = new HashSet<AgentAction>();
    }

    protected virtual void SetupGoals()
    {
        goals = new HashSet<AgentGoal>();
    }

    protected void SetupTimers()
    {
        statsTimer = new CountdownTimer(2f);
        statsTimer.OnTimerStop += () =>
        {
            UpdateStats();
            statsTimer.Start();
        };
        statsTimer.Start();

        locationTimer = new CountdownTimer(5f);
        locationTimer.OnTimerStop += () =>
        {
            UpdateLocationKnowledge();
            locationTimer.Start();
        };
        locationTimer.Start();
    }

    protected virtual void UpdateStats()
    {
       
    }

    public virtual void UpdateLocationKnowledge()
    {
        cachedClosestFood = villageManager.GetGrid().FindClosestResource(GetCellAtLocation(), ResourceType.Food, villageManager);
        cachedClosestWood = villageManager.GetGrid().FindClosestResource(GetCellAtLocation(), ResourceType.Wood, villageManager);
        cachedClosestStone = villageManager.GetGrid().FindClosestResource(GetCellAtLocation(), ResourceType.Stone, villageManager);
    }

    protected void UpdatePlanning()
    {

    }

    protected virtual void Update()
    {
        taskUpdated = false;

        statsTimer.Tick();
        locationTimer.Tick();

        if (currentAction == null)
        {
            if (debugEnabled) Debug.Log("Calculating potential new plan");
            CalculatePlan();
            if (actionPlan != null && actionPlan.Actions.Count > 0)
            {
                ResetPathfinding();

                currentGoal = actionPlan.AgentGoal;
                //if (debugEnabled) Debug.Log($"Goal: {currentGoal.Name} with {actionPlan.Actions.Count} actions in plan");
                currentAction = actionPlan.Actions.Pop();
                //if (debugEnabled) Debug.Log($"Popped action: {currentAction.Name}");

                #region Debug
                currentGoalName = currentGoal != null ? currentGoal.Name : "null";
                currentActionPlanLength = actionPlan != null ? actionPlan.Actions.Count().ToString() : "null";
                currentActionName = currentAction != null ? currentAction.Name : "null";
                #endregion

                // verify preconditions
                if (currentAction.Preconditions.All(b => b.Evaluate()))
                {
                    taskUpdated = true;
                    currentAction.Start();
                }
                else
                {
                    if (debugEnabled) Debug.Log("Preconditions not met, clearing current action and goal");
                    currentAction = null;
                    lastGoal = currentGoal;
                    currentGoal = null;

                    #region Debug
                    currentGoalName = currentGoal != null ? currentGoal.Name : "null";
                    currentActionPlanLength = actionPlan != null ? actionPlan.Actions.Count().ToString() : "null";
                    currentActionName = currentAction != null ? currentAction.Name : "null";
                    #endregion
                }
            }
        }

        if (actionPlan != null && currentAction != null)
        {
            currentAction.Update();

            if (currentAction.Complete)
            {
                taskUpdated = true;

                if (debugEnabled) Debug.Log($"{currentAction.Name} complete - {name}");
                currentAction.Stop();
                currentAction = null;

                if (actionPlan.Actions.Count == 0)
                {
                    if (debugEnabled) Debug.Log($"Plan complete - {name}");
                    lastGoal = currentGoal;
                    actionPlan = null;
                    currentGoal = null;

                    #region Debug
                    currentGoalName = currentGoal != null ? currentGoal.Name : "null";
                    currentActionPlanLength = actionPlan != null ? actionPlan.Actions.Count().ToString() : "null";
                    currentActionName = currentAction != null ? currentAction.Name : "null";
                    #endregion
                }
            }
        }
    }

    protected virtual void ResetPathfinding() { }

    protected void CalculatePlan()
    {
        float priorityLevel = currentGoal?.Priority ?? 0;

        HashSet<AgentGoal> goalsToCheck = goals;

        if (currentGoal != null)
        {
            //if (debugEnabled) Debug.Log("Current goal exists, checking goals with higher priority");
            goalsToCheck = new HashSet<AgentGoal>(goals.Where(g => g.Priority > priorityLevel));
            if (goalsToCheck.Count == 0) return;
            //Debug.Log("Checking higher priority goals (" + goalsToCheck.Count + ")");
        }

        ActionPlan potentialPlan = gPlanner.Plan(this, goalsToCheck, lastGoal);
        if (potentialPlan != null)
        {
            actionPlan = potentialPlan;
        }
    }

    public virtual HexCell GetCellAtLocation()
    {
        return null;
    }
}