// go to camp node
using UnityEngine;

public class GoToCampNode : Node
{
    public GoToCampNode() { }

    public override State Process(Agent agent)
    {
        if (agent.GoTo(agent.villageManager.GetGrid().GetCampfireCell()))
        {
            if (agent.GetCellAtLocation() != agent.villageManager.GetGrid().GetCampfireCell())
            {
                currentState = State.Running;
                //Debug.Log(agent.gameObject.name + " going to camp");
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
