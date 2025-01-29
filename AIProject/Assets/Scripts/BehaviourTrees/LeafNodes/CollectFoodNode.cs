using UnityEngine;

// remove food from current cell, add to village
public class CollectFoodNode : Node
{
    public CollectFoodNode() { }

    public override State Process(Agent agent)
    {
        agent.GetCellAtLocation().ChangeFood(-1);
        agent.villageManager.AddFood(1);

        //Debug.Log(agent.gameObject.name + " Collected Food");
        return State.Success;
    }
}
