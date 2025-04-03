public class GoToResoruceNode : NodeAgent
{
    public GoToResoruceNode() { }

    public override State Process(Agent agent)
    {
        HexCell closestResource = agent.villageManager.GetGrid().FindClosestResource(agent.GetCellAtLocation(), agent.GetFocusedResource());
        if (agent.GoTo(closestResource))
        {
            if (agent.GetCellAtLocation() != closestResource)
            {
                agent.currentTask = "Going to nearest " + agent.GetFocusedResource() + ", at " + closestResource;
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
