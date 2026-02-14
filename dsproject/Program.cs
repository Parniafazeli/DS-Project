namespace dsproject1;

using System.Collections.Generic;
using System.Text.RegularExpressions;

class Program
{
        static void Main(string[] args)
        {
            string expression=Console.ReadLine();
            string normalized =normalize(expression);
            Console.WriteLine("Normalized:" + normalized);
            List<Token> result=tokenize(normalized);
            Console.WriteLine("tokenizing...");
            Console.WriteLine("tokenized: ");
            foreach (var r in result)
            {
                Console.WriteLine($"{r.Name} : {r.Value}");
            }
            Console.WriteLine("Parsing...");
            Parser parser=new Parser(result);
            Node tree=parser.ParseExpr();
            Console.WriteLine("Parsing completed.");

            Console.WriteLine("\nExpression Tree :\n");
            TreePrinter.Print(tree);

            Console.WriteLine("\nEvaluating...");
            Evaluator evaluator=new Evaluator();
            double Resultexp=evaluator.Evaluate(tree);
            Console.WriteLine($"\nResult = {Resultexp}");

        }
        static List<(string Name, string Pattern)> tokens = new List<(string, string )>
        {
            ("NUMBER", @"\d+"),
            ("PLUS", @"\+"),
            ("MINUS", "-"),
            ("MULT", @"\*"),
            ("DIV", "/"),
            ("POWER", @"\^"),
            ("ROOT", @"√"),
            ("LPAREN", @"\("),
            ("RPAREN",@"\)"),
            ("SKIP", @"[ \t]+"),
            ("MISMATCH", @".")
            
        };
        static string normalize(string input)
        {
            string result="";
            int i=0;
            while (i < input.Length)
            {
                if (input[i] == '+' || input[i] == '-')
                {
                    int tedadminus = 0;
                    while (i < input.Length && (input[i] == '+' || input[i] == '-'))
                    {
                        if (input[i] == '-') tedadminus++;
                        i++;
                    }
            bool isunary;
            if(result.Length == 0 || "()+-*/^√".Contains(result[result.Length - 1]))
            {
                isunary = true;
            }
            else
            {
                isunary = false;
            }

            if (isunary)
            {
                if (tedadminus % 2 != 0)
                    result += '-';
            }
            else
            {
                if(tedadminus % 2 == 0)
                {
                        result += '+';
                }
                else
                {
                        result+= '-';
                }
            }
        }
        else
        {
            result += input[i];
            i++;
        }
    }
    return result;
        }
        static List<Token> tokenize(string input)
        {
            List<Token> result = new List<Token>();
            int i=0;
            while(i<input.Length)
            {
                foreach(var(Name, Pattern) in tokens){
                    Regex re=new Regex("^" + Pattern);
                    if (re.IsMatch(input.Substring(i)))
                    {
                        string value=re.Match(input.Substring(i)).Value;
                        if (Name != "SKIP"){
                            result.Add(new Token(Name,value));
                        }
                        i+=value.Length;
                        break;   
                    }
                }
            }
            return result;
        }
        
}
