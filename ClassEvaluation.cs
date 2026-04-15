using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShuntingYardAlgorithm
{
    class Evaluator
    {
        public double Evaluate(List<Token> tokens)
        {
            var stack = new Stack<double>();

            foreach (var token in tokens)
            {
                if (token.Type == TokenType.Number)
                {
                    stack.Push(ParseNumber(token.Value));
                    continue;
                }
                else if (token.Type == TokenType.Operator)
                {
                    if (stack.Count < 2)
                        throw new Exception("Incorrect sequence");

                    var right = stack.Pop();
                    var left = stack.Pop();

                    var result = ApplyOperator(token.Value, left, right);

                    stack.Push(result);
                    continue;
                }

                throw new Exception($"Undefined sign {token.Value}");
            }

            if (stack.Count != 1)
                throw new Exception($"Inaccurate token input error");

            return stack.Pop();
        }
        private double ParseNumber(string value)
        {
            return double.Parse(value);
        }
        private double ApplyOperator(string op, double left, double right)
        {
            return op switch
            {
                "+" => left + right,
                "-" => left - right,
                "*" => left * right,
                "/" => right == 0
                    ? throw new DivideByZeroException()
                    : left / right,
                "^" => Math.Pow(left, right),
                _ => throw new Exception($"Undefined sign {op}")
            };
        }
    }
}
