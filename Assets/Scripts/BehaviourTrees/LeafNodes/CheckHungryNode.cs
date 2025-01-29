using UnityEngine;

// return success if agent is hungry
public class CheckHungryNode : Node
{
    public CheckHungryNode() { }

    public override State Process(Agent agent)
    {
        if (agent.GetHungry())
        {
            //Debug.Log(agent.gameObject.name + " Get Hungry: true");
            currentState = State.Success;
            return currentState;
        }
        else
        {
            //Debug.Log(agent.gameObject.name + " Get Hungry: false");
            currentState = State.Failure;
            return currentState;
        }
    }
}