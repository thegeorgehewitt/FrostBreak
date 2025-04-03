// return success if agent has the collect food role
public class CheckCollectFoodRoleNode : NodeAgent
{
    public CheckCollectFoodRoleNode() { }

    public override State Process(Agent agent)
    {
        agent.currentTask = "Checking if food role is active";

        if (agent.GetRoles().Contains(Roles.CollectFood))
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
