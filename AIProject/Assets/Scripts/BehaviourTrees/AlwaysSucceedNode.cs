// define always succeed node
// process child and return success, indifferent of success or failure
public class AlwaysSucceedNode : Node
{
    private Node child;

    public AlwaysSucceedNode(Node child)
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
            default:
                currentState = State.Success;
                return currentState;
        }
    }
}
