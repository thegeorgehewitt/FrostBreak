// return success if agent is cold
public class CheckColdNode : NodeAgent
{
    public CheckColdNode() { }

    public override State Process(Agent agent)
    {
        agent.currentTask = "Checking if cold";

        if (agent.GetCold())
        {
            //Debug.Log(agent.gameObject.name + " Get Cold: true");
            currentState = State.Success;
            return currentState;
        }
        else
        {
            //Debug.Log(agent.gameObject.name + " Get Cold: false");
            currentState = State.Failure;
            return currentState;
        }
    }
}