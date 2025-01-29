using UnityEngine;

// return success if food present at node at location
public class CheckFoodPresentNode : Node
{
    public CheckFoodPresentNode() { }

    public override State Process(Agent agent)
    {
        if (agent.GetCellAtLocation().HasFood())
        {
            //Debug.Log(agent.gameObject.name + " Check Food Present: true");
            currentState = State.Success;
            return currentState;
        }
        else
        {
            //Debug.Log(agent.gameObject.name + " Check Food Present: false");
            currentState = State.Failure;
            return currentState;
        }
    }
}
