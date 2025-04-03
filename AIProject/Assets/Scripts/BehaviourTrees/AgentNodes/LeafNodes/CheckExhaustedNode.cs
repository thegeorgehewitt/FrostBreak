using UnityEngine;

// return success if agent is hungry
public class CheckExhaustedNode : NodeAgent
{
    public CheckExhaustedNode() { }

    public override State Process(Agent agent)
    {
        agent.currentTask = "Checking if exhausted";

        if (agent.GetExhausted())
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