using UnityEngine;

public class CheckResourceAvailableNode : NodeAgent
{
    public CheckResourceAvailableNode() { }

    public override State Process(Agent agent)
    {
        agent.currentTask = "Checking " + agent.GetFocusedResource() + " available";

        if (agent.villageManager.GetResourceAvailable(agent.GetFocusedResource()))
        {
            currentState = State.Success;
            return currentState;
        }
        else
        {
            //Debug.Log("No resource availabe:  " + agent.GetFocusedResource());
            currentState = State.Failure;
            return currentState;
        }
    }
}