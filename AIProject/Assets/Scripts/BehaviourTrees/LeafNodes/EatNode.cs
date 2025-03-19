// remove food from village and recover hunger
public class EatNode : Node
{
    public EatNode() { }

    public override State Process(Agent agent)
    {
        agent.currentTask = "Eating";

        agent.villageManager.ChangeResource(ResourceType.Food, -1);
        agent.Eat();

        return State.Success;
    }
}
