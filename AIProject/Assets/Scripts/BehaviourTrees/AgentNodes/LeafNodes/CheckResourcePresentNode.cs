public class CheckResourcePresentNode : NodeAgent
{
    public CheckResourcePresentNode() { }

    public override State Process(Agent agent)
    {
        agent.currentTask = "Checking " + agent.GetFocusedResource() + " is present";

        if (agent.GetCellAtLocation().HasResource(agent.GetFocusedResource()))
        {
            currentState = State.Success;
            return currentState;
        }
        else
        {
            currentState = State.Failure;
            return currentState;
        }
    }
}
