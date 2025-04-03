using UnityEngine;
using UnityEngine.InputSystem.Android;

// go to a random navigable cell
public class WanderNode : NodeAgent
{
    public WanderNode() { }

    public override State Process(Agent agent)
    {
        HexCell target = agent.GetTarget()? agent.GetTarget() : agent.villageManager.GetGrid().GetRandomNavigable();
        if (agent.GoTo(target))
        {
            if (agent.GetCellAtLocation() != target && !agent.GetStarving() && !agent.GetFreezing() && !agent.GetHungry() && !agent.GetCold())
            {
                agent.currentTask = "Wandering";
                currentState = State.Running;
            }
            else
            {
                agent.ResetPath();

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
