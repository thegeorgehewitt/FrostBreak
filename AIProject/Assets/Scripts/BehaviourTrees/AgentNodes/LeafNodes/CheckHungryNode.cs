using UnityEngine;

// return success if agent is hungry
public class CheckHungryNode : NodeAgent
{
    public CheckHungryNode() { }

    public override State Process(Agent agent)
    {
        agent.currentTask = "Checking if hungry";

        if (agent.GetHungry())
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