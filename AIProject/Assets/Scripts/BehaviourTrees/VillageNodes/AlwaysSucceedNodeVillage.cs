// define always succeed node
// process child and return success, indifferent of success or failure
public class AlwaysSucceedNodeVillage : NodeVillage
{
    private NodeVillage child;

    public AlwaysSucceedNodeVillage(NodeVillage child)
    {
        this.child = child;
    }

    public override State Process(VillageManager village)
    {
        switch (child.Process(village))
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
