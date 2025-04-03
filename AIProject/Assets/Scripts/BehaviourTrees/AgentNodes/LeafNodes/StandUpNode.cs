public class StandUpNode : NodeAgent
{
    public override State Process(Agent agent)
    {
        agent.animator.SetTrigger("StandUp");
        return State.Success;
    }
}
