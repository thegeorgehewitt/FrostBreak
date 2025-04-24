public class CheckResourceCollectableNode : NodeAgent
{
    public CheckResourceCollectableNode() { }

    public override State Process(Agent agent)
    {
        agent.currentTask = "Checking " + agent.GetFocusedResource() + " collectable";

        if (agent.villageManager.GetGrid().FindClosestResource(agent.GetCellAtLocation(), agent.GetFocusedResource(), agent.villageManager) != null)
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
