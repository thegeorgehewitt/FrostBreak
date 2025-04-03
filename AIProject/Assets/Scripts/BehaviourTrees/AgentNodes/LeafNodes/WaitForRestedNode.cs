// return running until agent has finished 'resting'
public class WaitForRestedNode : NodeAgent
{
    public WaitForRestedNode() { }

    public override State Process(Agent agent)
    {
        if (!agent.RestUp())
        {
            return State.Success;
        }
        else
        {
            agent.currentTask = "Resting up";
            return State.Running;
        }
    }
}
