using UnityEngine;

public class CheckFoodAvailableNode : Node
{
    public CheckFoodAvailableNode() { }

    public override State Process(Agent agent)
    {
        if(agent.villageManager.GetFoodAvailable())
        {
            //Debug.Log(agent.gameObject.name + " Get Food Available: true");
            currentState = State.Success;
            return currentState;
        }
        else
        {
            //Debug.Log(agent.gameObject.name + " Get Food Available: false");
            currentState = State.Failure;
            return currentState;
        }
    }
}