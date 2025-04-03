// return running until agent has finished 'warming'
public class WaitUntilWarmNode : NodeAgent
{
    public WaitUntilWarmNode() { }

    public override State Process(Agent agent)
    {
        if (agent.WarmUp())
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
