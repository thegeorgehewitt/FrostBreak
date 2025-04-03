public class SetResourceFoodNode : NodeAgent
{
    public SetResourceFoodNode() { }

    public override State Process(Agent agent)
    {
        agent.currentTask = "Setting resource focus: Food";

        agent.SetResource(ResourceType.Food);
        return State.Success;
    }
}

