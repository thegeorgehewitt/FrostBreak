using UnityEngine;

// go to nearest cell with food
public class GoToFoodNode : Node
{
    public GoToFoodNode() { }

    public override State Process(Agent agent)
    {
        HexCell closestFood = agent.villageManager.GetGrid().FindClosestFood(agent.GetCellAtLocation());
        if (agent.GoTo(closestFood))
        {
            if (agent.GetCellAtLocation() != closestFood)
            {
                currentState = State.Running;
                //Debug.Log(agent.gameObject.name + " going to food");
            }
            else
            {
                currentState = State.Success;
            }
            return currentState;
        }
        else
        {
            currentState = State.Failure;
            return currentState;
        }
    }
}
