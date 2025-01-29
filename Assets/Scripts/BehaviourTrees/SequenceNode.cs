using System.Collections.Generic;

// define sequence node
// process all children until one fails (failure), or all succeed (success)
public class SequenceNode : Node
{
    private List<Node> children;
    private int lastChild = -1;

    public SequenceNode(List<Node> children)
    {
        this.children = children;
    }

    public override State Process(Agent agent)
    {
        for (int i = lastChild + 1; i < children.Count; i++)
        {
            switch (children[i].Process(agent))
            {
                case State.Failure:
                    currentState = State.Failure;
                    lastChild = -1;
                    return currentState;
                case State.Running:
                    currentState = State.Running;
                    return currentState;
                default:
                    lastChild = i;
                    break;
            }
        }
        currentState = State.Success;
        lastChild = -1;
        return currentState;
    }
}
