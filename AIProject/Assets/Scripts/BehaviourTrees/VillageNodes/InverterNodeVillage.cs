// define inverter node
// process child and return the opposite state
public class InverterNodeVillage : NodeVillage
{
    private NodeVillage child;

    public InverterNodeVillage(NodeVillage child)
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
            case State.Success:
                currentState = State.Failure;
                return currentState;
            default:
                currentState = State.Success;
                return currentState;
        }
    }
}