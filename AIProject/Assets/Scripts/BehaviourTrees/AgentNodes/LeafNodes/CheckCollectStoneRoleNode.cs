// return success if agent has the collect stone role
public class CheckCollectStoneRoleNode : NodeAgent
{
    public CheckCollectStoneRoleNode() { }

    public override State Process(Agent agent)
    {
        agent.currentTask = "Checking if stone role is active";

        if (agent.GetRoles().Contains(Roles.CollectStone))
        {
            currentState = State.Success;
            return currentState;
        }
        else
        {
            currentState = State.Failure;
            return currentState;
        }
    }
}
