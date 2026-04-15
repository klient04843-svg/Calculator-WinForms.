using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShuntingYardAlgorithm
{
    public enum TokenType
    {
        Number,
        Operator,
        LeftParenthesis,
        RightParenthesis
    }
    class Token
    {
        public TokenType Type { get; }
        public string Value { get; }

        public Token(TokenType type, string value)
        {
            Type = type;
            Value = value;
        }

        public override string ToString() => Value;
    }
    class Tokenizer
    {
        public List<Token> Tokenize(string expression)
        {
            var tokens = new List<Token>();
            int i = 0;

            while (i < expression.Length)
            {
                char c = expression[i];

                if (char.IsWhiteSpace(c))
                {
                    i++;
                    continue;
                }

                if (char.IsDigit(c) || c == ',')
                {
                    var number = ReadNumber(expression, ref i);
                    tokens.Add(new Token(TokenType.Number, number));
                    continue;
                }

                if (c == '(')
                {
                    tokens.Add(new Token(TokenType.LeftParenthesis, "("));
                    i++;
                    continue;
                }
                if (c == ')') 
                {
                    tokens.Add(new Token(TokenType.RightParenthesis, ")"));
                    i++;
                    continue;
                }

                if (IsOperator(c))
                {
                    if (c == '-' && IsUnaryMinus(tokens))
                    {
                        i++;
                        var number = "-" + ReadNumber(expression, ref i);
                        tokens.Add(new Token(TokenType.Number, number));
                        continue;
                    }

                    tokens.Add(new Token(TokenType.Operator, c.ToString()));
                    i++;
                    continue;
                }

                throw new Exception($"Unknown sign {c}");
            }

            return tokens;
        }
        
        private string ReadNumber(string expr, ref int i)
        {
            int start = i;

            while (i < expr.Length
                && (char.IsDigit(expr[i]) || expr[i] == ','))
            {
                i++;
            }

            return expr.Substring(start, i - start);
        }
        private bool IsOperator(char c)
        {
            return c == '+' || c == '-' 
                || c == '*' || c == '/' || c == '^';
        }
        private bool IsUnaryMinus(List<Token> tokens)
        {
            if (tokens.Count == 0)
                return true;

            var last = tokens[^1];

            return last.Type == TokenType.Operator
                || last.Type == TokenType.LeftParenthesis;
        }
    }
}
