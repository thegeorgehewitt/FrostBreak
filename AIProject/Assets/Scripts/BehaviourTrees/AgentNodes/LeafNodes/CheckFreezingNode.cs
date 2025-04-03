using UnityEngine;

// return success if agent is freezing
public class CheckFreezingNode : NodeAgent
{
    public CheckFreezingNode() { }

    public override State Process(Agent agent)
    {
        agent.currentTask = "Checking if freezing";

        if (agent.GetFreezing())
        {
            //Debug.Log(agent.gameObject.name + " Get Freezing: true");
            currentState = State.Success;
            return currentState;
        }
        else
        {
            //Debug.Log(agent.gameObject.name + " Get Freezing: false");
            currentState = State.Failure;
            return currentState;
        }
    }
}