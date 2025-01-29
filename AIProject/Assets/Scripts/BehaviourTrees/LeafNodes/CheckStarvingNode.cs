using UnityEngine;

// return success if agent is starving
public class CheckStarvingNode : Node
{
    public CheckStarvingNode() { }

    public override State Process(Agent agent)
    {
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