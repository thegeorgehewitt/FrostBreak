// return success if agent has the collect wood role
public class CheckCollectWoodRoleNode : NodeAgent
{
    public CheckCollectWoodRoleNode() { }

    public override State Process(Agent agent)
    {
        agent.currentTask = "Checking if wood role is active";

        if (agent.GetRoles().Contains(Roles.CollectWood))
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
