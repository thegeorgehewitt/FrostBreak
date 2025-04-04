public class GoToResoruceNode : NodeAgent
{
    public GoToResoruceNode() { }

    public override State Process(Agent agent)
    {
        switch (agent.GoToClosestResource())
        {
            case State.Running:
                agent.currentTask = "Going to nearest " + agent.GetFocusedResource();
                currentState = State.Running;
                break;
            case State.Success:
                currentState = State.Success;
                break;
            case State.Failure:
                currentState = State.Failure;
                break;
            default:
                break;
        }

        return currentState;
    }
}
