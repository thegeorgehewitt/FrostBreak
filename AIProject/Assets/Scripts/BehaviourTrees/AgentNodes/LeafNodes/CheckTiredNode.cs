using UnityEngine;

// return success if agent is hungry
public class CheckTiredNode : NodeAgent
{
    public CheckTiredNode() { }

    public override State Process(Agent agent)
    {
        agent.currentTask = "Checking if tired";

        if (agent.GetTired())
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