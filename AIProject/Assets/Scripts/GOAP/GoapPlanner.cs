using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public interface IGoapPlanner
{
    ActionPlan Plan(GoapAgent agent, HashSet<AgentGoal> goals, AgentGoal mostRecentGoal = null);
}

public class GoapPlanner : IGoapPlanner
{
    public ActionPlan Plan(GoapAgent agent, HashSet<AgentGoal> goals, AgentGoal mostRecentGoal = null)
    {
        if (goals.Count == 0)
        {
            if (agent.debugEnabled) Debug.Log("No goals to check.");
            return null;
        }

        List<AgentGoal> viableGoals;
        viableGoals = goals.Where(g => g.Preconditions.Count == 0 ||g.Preconditions.All(b => b.Evaluate())).ToList();

        List<AgentGoal> orderedGoals = viableGoals
            .Where(g => g.DesiredEffects.Any(b => !b.Evaluate()))
            .OrderByDescending(g => g == mostRecentGoal ? g.Priority - 0.01 : g.Priority)
            .ToList();

        foreach (AgentGoal goal in orderedGoals)
        {
            if (agent.debugEnabled) Debug.Log($"Checking for goal {goal.Name}.");


            Node goalNode = new Node(null, null, goal.DesiredEffects, 0);

            // try to find path - return path
            if (FindPath(goalNode, agent.actions, agent))
            {
                if (goalNode.IsLeafDead) continue; // if goal has no leaves/action, try next

                Stack<AgentAction> actionStack = new Stack<AgentAction>();
                while (goalNode.Leaves.Count > 0)
                {
                    Node cheapestLeaf = goalNode.Leaves.OrderBy(leaf => leaf.Cost).First();
                    goalNode = cheapestLeaf;
                    actionStack.Push(cheapestLeaf.Action);
                }

                if (agent.debugEnabled) Debug.LogWarning("Plan found for " + goal + ".");

                return new ActionPlan(goal, actionStack, goalNode.Cost);
            }
        }

        if (agent.debugEnabled) Debug.LogWarning("Failed to find plan.");
        return null;
    }

    bool FindPath(Node parent, HashSet<AgentAction> actions, GoapAgent agent)
    {
        var orderedActions = actions.OrderBy(a => a.Cost);

        foreach (AgentAction action in orderedActions)
        {
            if (agent.debugEnabled) Debug.Log("Trying action: " + action.Name);

            HashSet<AgentBelief> requriedEffects = parent.RequiredEffects;

            requriedEffects.RemoveWhere(b => b.Evaluate()); // remove beliefs that are already satisfied

            if (requriedEffects.Count == 0)
            {
                if (agent.debugEnabled) Debug.Log("All requirements met.");

                return true;
            }

            if (action.Effects.Any(requriedEffects.Contains))
            {
                if (agent.debugEnabled) Debug.Log("Action found: " + action.Name + ", adding node.");

                var newRequiredEffects = new HashSet<AgentBelief>(requriedEffects);
                newRequiredEffects.ExceptWith(action.Effects);
                newRequiredEffects.UnionWith(action.Preconditions);

                HashSet<AgentAction> newAvailableActions = new HashSet<AgentAction>(actions); // these
                //newAvailableActions.Remove(action); // stop repeated actions (maybe remove)

                Node newNode = new Node(parent, action, newRequiredEffects, parent.Cost + action.Cost);

                //iterate with new node
                if (FindPath(newNode, actions, agent))
                {
                    parent.Leaves.Add(newNode);
                    newRequiredEffects.ExceptWith(newNode.Action.Preconditions);

                    if (agent.debugEnabled) Debug.Log("Adding " + newNode.Action.Name);

                }

                // if all affects satisfied - plan found
                if (newRequiredEffects.Count == 0)
                {
                    return true;
                }
            }
            else
            {
                if (agent.debugEnabled) Debug.Log("No suitable actions found.");

            }
        }
        return false; // failed to find solution in this recursion
    }
}

public class Node
{
    public Node Parent { get; }
    public AgentAction Action { get; }
    public HashSet<AgentBelief> RequiredEffects { get; }
    public List<Node> Leaves { get; }
    public float Cost {  get; }

    public bool IsLeafDead => Leaves.Count == 0 && Action == null;

    public Node(Node parent, AgentAction action, HashSet<AgentBelief> effects, float cost)
    {
        Parent = parent;
        Action = action;
        RequiredEffects = new HashSet<AgentBelief>(effects);
        Leaves = new List<Node>();
        Cost = cost;
    }
}

public class ActionPlan
{
    public AgentGoal AgentGoal { get; }
    public Stack<AgentAction> Actions { get; }
    public float TotalCost { get; set; }

    public ActionPlan(AgentGoal agentGoal, Stack<AgentAction> actions, float totalCost)
    {
        AgentGoal = agentGoal;
        Actions = actions;
        TotalCost = totalCost;
    }

}
