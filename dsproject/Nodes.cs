public abstract class Node{}
public class Number: Node
{
    public string Value;
    public Number(string value)
    {
        this.Value = value;
    }
}
public class UnaryNode: Node
{
    public string Operator;
    public Node node;
    public UnaryNode(string op, Node childnode)
    {
        this.Operator=op;
        this.node=childnode;
    }
}
public class BinaryNode: Node
{
    public string Operator;
    public Node left;
    public Node right;
    public BinaryNode( Node leftnode,string op, Node rightnode)
    {
        this.Operator=op;
        this.left=leftnode; 
        this.right=rightnode;
    }
}