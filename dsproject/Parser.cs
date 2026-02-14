public class Parser
{
    public List<Token> tokens;
    public int position;
    public Parser(List<Token> tokens)
    {
        this.tokens = tokens;
    }

    public Token Current
    {
        get
        {
            if (position >= tokens.Count)
            {
                return null;
            }
            return tokens[position];
        }

    }
    
    public Token Matching(string token)
    {
        
        if (Current!=null && Current.Name == token)
        {
            Token t=Current;
            position++;
            return t;
        }
        else
        {
            throw new InvalidOperationException("expected token not found!");
        }
    }
    private Node ParseFactor()
    {
        if (Current == null)
        {
            throw new Exception();
        }
        if (Current!=null && Current.Name == "NUMBER")
        {
            string value=Current.Value;
            Matching("NUMBER");
            return new Number(value);
        }
        else if (Current != null && Current.Name == "LPAREN")
        {
            Matching("LPAREN");
            Node expression = ParseExpr();
            Matching("RPAREN");
            return expression;
        }
        throw new InvalidOperationException();
    }
    private Node ParseUnary()
    {
        if(Current!=null && (Current.Name=="PLUS" || Current.Name == "MINUS"))
        {
            string Op=Current.Value;
            Matching(Current.Name); 
            Node child = ParseUnary();
            return new UnaryNode(Op,child);
        }
        return ParseFactor();
    }
    private Node ParseRoot()
    {
        if(Current!=null && Current.Name == "ROOT")
        {
            string Op=Current.Value;
            Matching("ROOT");
            Node node=ParseRoot();
            return new UnaryNode(Op,node);
        }
        return ParseUnary();
    }
    private Node ParsePower()
    {
        Node leftnode=ParseRoot();
        while(Current!=null && Current.Name=="POWER"){
            Matching("POWER");
            Node rightnode=ParsePower();
            leftnode=new BinaryNode(leftnode,"^",rightnode);
        }
        return leftnode;
    }

    private Node ParseTerm()
    {
        Node leftnode = ParsePower();
        while (Current != null && (Current.Name == "MULT" || Current.Name == "DIV"))
        {
            string op = Current.Value;
            Matching(Current.Name);
            Node rightnode = ParsePower();
            leftnode = new BinaryNode(leftnode, op, rightnode);
        }

        return leftnode;
    }

    public Node ParseExpr()
    {
        Node leftnode = ParseTerm();

        while (Current != null && (Current.Name == "PLUS" || Current.Name == "MINUS"))
        {
            string op = Current.Value;
            Matching(Current.Name);
            Node rightnode = ParseTerm();
            leftnode = new BinaryNode(leftnode, op, rightnode);
        }

    return leftnode;
    }

}

