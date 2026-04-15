using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace ShuntingYardAlgorithm
{
    public enum Associativity
    {
        Left,
        Right
    }
    class OperatorInfo
    {
        public int Precedence { get; }
        public Associativity Associativity { get; }

        public OperatorInfo(int precedence, Associativity associativity) 
        {
            Precedence = precedence;
            Associativity = associativity;
        }
    }
    static class OperatorTable
    {
        public static readonly Dictionary<string, OperatorInfo> Operators =
            new Dictionary<string, OperatorInfo>
            {
                { "+", new OperatorInfo(1, Associativity.Left)},
                { "-", new OperatorInfo(1, Associativity.Left)},
                {"*", new OperatorInfo(2, Associativity.Left)},
                {"/", new OperatorInfo(2, Associativity.Left)},
                {"^", new OperatorInfo(3, Associativity.Right)}
            };
    }
    class ShuntingYardParser
    {
        public List<Token> Parse(List<Token> tokens)
        {
            var output = new List<Token>();
            var operators = new Stack<Token>();

            foreach (var token in tokens)
            {
                switch (token.Type)
                {
                    case TokenType.Number :
                        output.Add(token);
                        break;

                    case TokenType.Operator:
                        HandleOperator(token, operators, output);
                        break;

                    case TokenType.LeftParenthesis:
                        operators.Push(token);
                        break;

                    case TokenType.RightParenthesis :
                        HandleRightParenthesis(operators, output);
                        break;
                }
            }

            while (operators.Count > 0)
            {
                var op = operators.Pop();

                if (op.Type == TokenType.LeftParenthesis)
                    throw new Exception("Parentheses are not closed");

                output.Add(op);
            }

            return output;
        }
        private void HandleOperator(Token token, Stack<Token> operators, List<Token> output)
        {
            var o1 = OperatorTable.Operators[token.Value];

            while (operators.Count > 0 && operators.Peek().Type == TokenType.Operator)
            {
                var o2Token = operators.Peek();
                var o2 = OperatorTable.Operators[o2Token.Value];

                bool shouldPop =
                    (o1.Associativity == Associativity.Left && o1.Precedence <= o2.Precedence) ||
                    (o1.Associativity == Associativity.Right && o1.Precedence < o2.Precedence);

                if (!shouldPop)
                    break;

                output.Add(operators.Pop());
            }

            operators.Push(token);
        }
        private void HandleRightParenthesis(Stack<Token> operators, List<Token> output)
        {
            while (operators.Count > 0 && operators.Peek().Type != TokenType.LeftParenthesis)
            {
                output.Add(operators.Pop());
            }

            if (operators.Count == 0)
                throw new Exception("Excessive right parenthesis");

            operators.Pop();
        }
    }
}
