public class SetResourceWoodNode : Node
{
    public SetResourceWoodNode() { }

    public override State Process(Agent agent)
    {
        agent.currentTask = "Setting resource focus: Wood";

        agent.SetResource(ResourceType.Wood);
        return State.Success;
    }
}

