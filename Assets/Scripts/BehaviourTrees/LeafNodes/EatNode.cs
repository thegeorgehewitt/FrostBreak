// remove food from village and recover hunger
public class EatNode : Node
{
    public EatNode() { }

    public override State Process(Agent agent)
    {
        agent.villageManager.RemoveFood();
        agent.Eat();

        return State.Success;
    }
}
