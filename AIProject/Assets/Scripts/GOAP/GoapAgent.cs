using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using static CollectStoneStrategy;

public abstract class GoapAgent : MonoBehaviour
{
    protected bool isNight;

    CountdownTimer statsTimer;
    CountdownTimer failedCooloffTimer;

    AgentGoal lastGoal;
    public AgentGoal currentGoal;
    public ActionPlan actionPlan;
    public AgentAction currentAction;

    public Dictionary<string, AgentBelief> beliefs;
    public HashSet<AgentAction> actions;
    public HashSet<AgentGoal> goals;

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
        //aStarAgent = GetComponent<AStarAgent>();
        gPlanner = new GoapPlanner();
    }

    public virtual void Initialise()
    {
        SetupTimers();
        SetupBeliefs();
        SetupActions();
        SetupGoals();
    }

    public virtual void Initialise(VillageManager villageManager, BezierSpline spline) { }
    public virtual void Initialise(VillageManager villageManager) { }

    protected virtual BeliefFactory SetupBeliefs()
    {
        beliefs = new Dictionary<string, AgentBelief>();
        BeliefFactory factory = new BeliefFactory(this, beliefs);

        factory.AddBelief("IsNight", () => isNight);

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

        failedCooloffTimer = new CountdownTimer(1f);
    }

    protected virtual void UpdateStats()
    {
       
    }

    protected void UpdatePlanning()
    {

    }

    protected void Update()
    {
        statsTimer.Tick();

        if (failedCooloffTimer.IsActive)
        {
            failedCooloffTimer.Tick();
            return;
        }

        if (currentAction == null)
        {
            if (this is GoapVillage) Debug.Log("Calculating potential new plan");
            CalculatePlan();

            if (actionPlan == null)
            {
                failedCooloffTimer.Start();
            }

            if (actionPlan != null && actionPlan.Actions.Count > 0)
            {
                ResetPathfinding();

                currentGoal = actionPlan.AgentGoal;
                if (this is GoapVillage) Debug.Log($"Goal: {currentGoal.Name} with {actionPlan.Actions.Count} actions in plan");
                currentAction = actionPlan.Actions.Pop();
                if (this is GoapVillage) Debug.Log($"Popped action: {currentAction.Name}");

                // verify preconditions
                if (currentAction.Preconditions.All(b => b.Evaluate()))
                {
                    currentAction.Start();
                }
                else
                {
                    if (this is GoapVillage) Debug.Log("Preconditions not met, clearing current action and goal");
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
                if (this is GoapVillage) Debug.Log($"{currentAction.Name} complete - {name}");
                currentAction.Stop();
                currentAction = null;

                if (actionPlan.Actions.Count == 0)
                {
                    if (this is GoapVillage) Debug.Log("Plan complete - {name}");
                    lastGoal = currentGoal;
                    actionPlan = null;
                    currentGoal = null;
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
            Debug.Log("Current goal exists, checking goals with higher priority");
            goalsToCheck = new HashSet<AgentGoal>(goals.Where(g => g.Priority > priorityLevel));
        }

        ActionPlan potentialPlan = gPlanner.Plan(this, goalsToCheck, lastGoal);
        if (potentialPlan != null)
        {
            actionPlan = potentialPlan;
        }
    }
}