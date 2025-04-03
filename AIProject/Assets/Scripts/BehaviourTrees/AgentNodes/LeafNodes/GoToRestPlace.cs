public class GoToRestPlace : NodeAgent
{
    public GoToRestPlace() { }

    public override State Process(Agent agent)
    {
        agent.currentTask = "Checking for place to rest";
        
        return State.Running; // find and GoTo rest place
    }
}
