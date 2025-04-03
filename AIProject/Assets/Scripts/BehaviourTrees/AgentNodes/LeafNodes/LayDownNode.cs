public class LayDownNode : NodeAgent
{
    public override State Process(Agent agent)
    {
        agent.animator.SetTrigger("LayDown");
        return State.Success;
    }
}
