public class SetResourceStoneNode : NodeAgent
{
    public SetResourceStoneNode() { }

    public override State Process(Agent agent)
    {
        agent.currentTask = "Setting resource focus: Stone";

        agent.SetResource(ResourceType.Stone);
        return State.Success;
    }
}

