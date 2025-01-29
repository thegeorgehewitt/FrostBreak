using UnityEngine;

public class CheckFoodCollectableNode : Node
{
    public CheckFoodCollectableNode() { }

    public override State Process(Agent agent)
    {
        if (agent.villageManager.GetGrid().FindClosestFood(agent.GetCellAtLocation()) != null)
        {
            //Debug.Log(agent.gameObject.name + " Check Food Collectable: true");
            currentState = State.Success;
            return currentState;
        }
        else
        {
            //Debug.Log(agent.gameObject.name + " Check Food Collectable: false");
            currentState = State.Failure;
            return currentState;
        }
    }
}
