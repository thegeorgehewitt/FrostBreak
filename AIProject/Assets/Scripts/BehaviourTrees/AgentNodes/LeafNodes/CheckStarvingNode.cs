using UnityEngine;

// return success if agent is starving
public class CheckStarvingNode : NodeAgent
{
    public CheckStarvingNode() { }

    public override State Process(Agent agent)
    {
        agent.currentTask = "Checking if starving";

        if (agent.GetStarving())
        {
            //Debug.Log(agent.gameObject.name + " Get Starving: true");
            currentState = State.Success;
            return currentState;
        }
        else
        {
            //Debug.Log(agent.gameObject.name + " Get Starving: false");
            currentState = State.Failure;
            return currentState;
        }
    }
}