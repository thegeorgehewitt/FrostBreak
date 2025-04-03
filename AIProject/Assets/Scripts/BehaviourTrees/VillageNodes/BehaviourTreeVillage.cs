// class to define a behaviour tree with a reference to the tree's base node
public class BehaviourTreeVillage
{
    private NodeVillage rootNode;

    public BehaviourTreeVillage(NodeVillage rootNode) // construct class
    {
        this.rootNode = rootNode;
    }

    public void Begin(VillageManager manager)
    {
        rootNode?.Process(manager); // if rootNode is valid, execute
    }
}
