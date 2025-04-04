using UnityEngine;
using UnityEngine.InputSystem.Android;

// go to a random navigable cell
public class WanderNode : NodeAgent
{
    public WanderNode() { }

    public override State Process(Agent agent)
    {
        HexCell target = agent.GetTarget()? agent.GetTarget() : agent.villageManager.GetGrid().GetRandomNavigable();
        switch (agent.GoTo(target))
        {
            case State.Running:
                agent.currentTask = "Wandering";
                currentState = State.Running;
                break;
            case State.Success:
                currentState = State.Success;
                break;
            case State.Failure:
                currentState = State.Failure;
                break;

        }
        return currentState;
    }
}
