using UnityEngine;

public class CheckSufficientFoodNode : Node
{
    public CheckSufficientFoodNode() { }

    public override State Process(Agent agent)
    {
        if (agent.villageManager.CheckSufficientFood())
        {
            //Debug.Log(agent.gameObject.name + " Check Sufficient Food Available: true");
            currentState = State.Success;
            return currentState;
        }
        else
        {
            //Debug.Log(agent.gameObject.name + "  Check Sufficient Food Available: false");
            currentState = State.Failure;
            return currentState;
        }
    }
}