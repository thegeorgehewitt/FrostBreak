// go to camp node
using UnityEngine;

public class GoToCampNode : NodeAgent
{
    public GoToCampNode() { }

    public override State Process(Agent agent)
    {
        switch (agent.GoTo(agent.villageManager.GetGrid().GetCampfireCell(agent.villageManager)))
        {
            case State.Success:
                return State.Success;
            case State.Running:
                agent.currentTask = "Going to Camp";
                return State.Running;
            case State.Failure:
                return State.Failure;
            default:
                return State.Failure;
        }
    }
}
