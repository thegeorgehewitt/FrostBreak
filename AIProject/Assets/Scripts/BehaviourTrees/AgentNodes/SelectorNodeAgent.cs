using System.Collections.Generic;

// define selector node
// process all children until one succeeds (success), or all fail (failure)
public class SelectorNodeAgent : NodeAgent
{
    private List<NodeAgent> children;
    private int lastChild = -1;

    public SelectorNodeAgent(List<NodeAgent> children)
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
                    lastChild = i;
                    break;
                case State.Running:
                    currentState = State.Running;
                    return currentState;
                case State.Success:
                    currentState = State.Success;
                    lastChild = -1;
                    return currentState;
            }
        }
        currentState = State.Failure;
        lastChild = -1;
        return currentState;
    }
}
