public class Evaluator{

    public Evaluator() { }
    public double Evaluate(Node node)
    {
        if(node is Number number)
        {
         double value=double.Parse(number.Value);
         return value;
        }
        else if(node is UnaryNode unaryNode)
        {
            double Child=Evaluate(unaryNode.node);
            if( unaryNode.Operator=="+"){return Child;}
            else if( unaryNode.Operator=="-"){return -Child;}
            else if( unaryNode.Operator=="√"){return Math.Sqrt(Child);}
            else
            {
                throw new Exception("Invalid Unary op!");
            }
        }
        else if(node is BinaryNode binaryNode)
        {
            double leftchild=Evaluate(binaryNode.left);
            double rightchild=Evaluate(binaryNode.right);
            if(binaryNode.Operator == "+")
            {
                return leftchild+rightchild;
            }
            else if(binaryNode.Operator == "-")
            {
                return leftchild-rightchild;
            }
            else if( binaryNode.Operator == "*")
            {
                return leftchild*rightchild;
            }
            else if( binaryNode.Operator=="/" && rightchild != 0)
            {
                return leftchild/rightchild;
            }
            else if(binaryNode.Operator == "^")
            {
                return Math.Pow(leftchild, rightchild);
            }
            else
            {
                throw new Exception("Unknown operator");
            }
        }
        else
            {
                throw new Exception("Unknown node!");
            }
    
    }
    }