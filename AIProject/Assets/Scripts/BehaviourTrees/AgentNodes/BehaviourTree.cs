// class to define a behaviour tree with a reference to the tree's base node
public class BehaviourTreeAgent
{
    private NodeAgent rootNode;

    public BehaviourTreeAgent(NodeAgent rootNode) // construct class
    {
        this.rootNode = rootNode;
    }

    public void Begin(Agent agent)
    {
        rootNode?.Process(agent); // if rootNode is valid, execute
    }
}
