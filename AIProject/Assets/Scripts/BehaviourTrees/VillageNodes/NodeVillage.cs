// define base node
// track state and define function for execution
public abstract class NodeVillage
{ 
    public enum State { Running, Success, Failure }
    protected State currentState;
    public State CurrentState => currentState; // expression-bodied property definiton (read-only access to currentState)

    public abstract State Process(VillageManager manager);
}