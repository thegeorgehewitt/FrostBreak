public class CollectResourceNode : NodeAgent
{
    public CollectResourceNode() { }

    public override State Process(Agent agent)
    {
        agent.currentTask = "Collecting " + agent.GetFocusedResource();

        agent.GetCellAtLocation().UpdateResource(agent.GetFocusedResource(), -1);
        agent.villageManager.ChangeResource(agent.GetFocusedResource(), 1);

        return State.Success;
    }
}
