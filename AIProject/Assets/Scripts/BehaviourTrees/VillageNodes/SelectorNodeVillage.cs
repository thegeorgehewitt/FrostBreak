using System.Collections.Generic;

// define selector node
// process all children until one succeeds (success), or all fail (failure)
public class SelectorNodeVillage : NodeVillage
{
    private List<NodeVillage> children;
    private int lastChild = -1;

    public SelectorNodeVillage(List<NodeVillage> children)
    {
        this.children = children;
    }

    public override State Process(VillageManager village)
    {
        for (int i = lastChild + 1; i < children.Count; i++)
        {
            switch (children[i].Process(village))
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
