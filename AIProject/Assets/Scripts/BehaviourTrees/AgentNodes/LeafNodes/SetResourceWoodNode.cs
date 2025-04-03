public class SetResourceWoodNode : NodeAgent
{
    public SetResourceWoodNode() { }

    public override State Process(Agent agent)
    {
        agent.currentTask = "Setting resource focus: Wood";

        agent.SetResource(ResourceType.Wood);
        return State.Success;
    }
}

