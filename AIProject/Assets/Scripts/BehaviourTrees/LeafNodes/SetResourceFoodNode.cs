public class SetResourceFoodNode : Node
{
    public SetResourceFoodNode() { }

    public override State Process(Agent agent)
    {
        agent.currentTask = "Setting resource focus: Food";

        agent.SetResource(ResourceType.Food);
        return State.Success;
    }
}

