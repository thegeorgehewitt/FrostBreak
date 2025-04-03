// go to camp node
using UnityEngine;

public class GoToCampNode : NodeAgent
{
    public GoToCampNode() { }

    public override State Process(Agent agent)
    {
        if (agent.GoTo(agent.villageManager.GetGrid().GetCampfireCell()))
        {
            if (agent.GetCellAtLocation() != agent.villageManager.GetGrid().GetCampfireCell())
            {
                agent.currentTask = "Going to Camp";
                currentState = State.Running;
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
