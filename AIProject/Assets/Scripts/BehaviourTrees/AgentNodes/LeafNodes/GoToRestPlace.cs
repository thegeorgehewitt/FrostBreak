public class GoToRestPlace : NodeAgent
{
    public GoToRestPlace() { }

    public override State Process(Agent agent)
    {
        agent.currentTask = "Checking for place to rest";

        switch (agent.GoTo(agent.villageManager.GetRestPlace(agent.GetCellAtLocation())))
        {
            case State.Success:
                return State.Success;
            case State.Running:
                agent.currentTask = "Going to nearest rest place";
                return State.Running;
            case State.Failure:
                return State.Failure;
            default:
                return State.Failure;
        }
    }
}
