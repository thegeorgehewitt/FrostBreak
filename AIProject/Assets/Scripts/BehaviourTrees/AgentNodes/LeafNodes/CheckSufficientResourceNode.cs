using UnityEngine;

public class CheckSufficientResourcedNode : NodeAgent
{
    public CheckSufficientResourcedNode() { }

    public override State Process(Agent agent)
    {
        agent.currentTask = "Checking if sufficient" + agent.GetFocusedResource() + " available";

        if (agent.villageManager.CheckSufficientResource(agent.GetFocusedResource()))
        {
            currentState = State.Success;
            return currentState;
        }
        else
        {
            currentState = State.Failure;
            return currentState;
        }
    }
}