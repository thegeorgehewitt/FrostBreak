// define inverter node
// process child and return the opposite state
public class InverterNodeAgent : NodeAgent
{
    private NodeAgent child;

    public InverterNodeAgent(NodeAgent child)
    {
        this.child = child;
    }

    public override State Process(Agent agent)
    {
        switch (child.Process(agent))
        {
            case State.Running:
                currentState = State.Running;
                return currentState;
            case State.Success:
                currentState = State.Failure;
                return currentState;
            default:
                currentState = State.Success;
                return currentState;
        }
    }
}
