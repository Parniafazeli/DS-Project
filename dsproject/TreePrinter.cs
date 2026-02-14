public static class TreePrinter
{
    public static void Print(Node node)
    {
        Print(node, "", true);
    }

    private static void Print(Node node, string space, bool isLastchild)
    {
        if (node == null) return;

        Console.Write(space);

        if(isLastchild)
        {
            Console.Write("└── ");
        }
        else
        {
            Console.Write("├── ");
        }


        if (node is BinaryNode binaryNode)
        {
            Console.WriteLine(binaryNode.Operator);
            if (isLastchild)
            {
                Print(binaryNode.left,  space + "    ", false);
                Print(binaryNode.right, space + "    ", true);
            }
            else
            {
                Print(binaryNode.left,  space + "│   ", false);
                Print(binaryNode.right, space + "│   ", true);
            }
        }
        else if (node is UnaryNode unaryNode)
        {
            Console.WriteLine(unaryNode.Operator);
            if(isLastchild)
            {
                Print(unaryNode.node, space + "    ", true);
            }
            else
            {
                Print(unaryNode.node, space + "│   ", true);
            }
            
        }
        else if (node is Number n)
        {
            Console.WriteLine(n.Value);
        }
    }
}
