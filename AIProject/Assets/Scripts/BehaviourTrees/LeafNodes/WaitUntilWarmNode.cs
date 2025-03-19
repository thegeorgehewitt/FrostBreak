// return running until agent has finished 'warming'
public class WaitUntilWarmNode : Node
{
    public WaitUntilWarmNode() { }

    public override State Process(Agent agent)
    {
        if (agent.WarmedUp())
        {
            return State.Success;
        }
        else
        {
            agent.currentTask = "Warming up";
            return State.Running;
        }
    }
}
