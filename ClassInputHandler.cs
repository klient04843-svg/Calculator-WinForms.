using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace UserInterfaceHandler
{
    class InputHandler
    {
        public bool HasParenthesesValidated(string text)
        {
            if (text.Length < 2)
                return false;

            int balance = 0;

            foreach (var c in text)
            {
                if (c == '(')
                    balance++;
                else if (c == ')')
                    balance--;

                if (balance < 0)
                    return false;
            }

            return balance == 0;
        }

        public string AddParenthesis(string text, string sign)
        {
            if ( (sign.Length != 1) || (!IsParenthesis(sign[0])) )
                throw new ArgumentException($"Undefined sign. Method expects '(', or ')'",
                nameof(sign));

            if (sign == "(")
            {
                if (text.Length > 0 && char.IsDigit(text[^1]))
                    return text + "*" + sign;
                
                return text + sign;
            }
            else if (sign == ")")
            {
                if (IsExpressionInside(text))
                    return text + sign;
            }

            return text;
        }

        public string AddMathSign(string text, string mathSign)
        {
            if ( (mathSign.Length != 1) || (!IsMathSign(mathSign[0])) )
                throw new ArgumentException($"Undefined sign. Method expects operator.",
                nameof(mathSign));

            if (text.Length == 0)
            {
                if (mathSign == "-")
                    return text + mathSign;

                return text;
            }

            if ( (IsMathSign(text[^1])) || (text[^1] == ',')
                || (text[^1] == '(') )
                return text;

            return text + mathSign;
        }

        public string AddPoint(string text, string point)
        {
            if (text.Length == 0)
                return text;

            if (IsMathSign(text[^1]))
                return text;

            int i = text.Length - 1;
            while (i != 0 && char.IsDigit(text[i]))
                i--;
        
            if (text[i] == point[0])
                return text;
        
            return text + point;
        }

        public string AddDigit(string text, string digit)
        {
            if ( (digit.Length != 1) || (!char.IsDigit(digit[0])) )
                throw new ArgumentException($"Undefined digit. Method expects digit sign.",
                nameof(digit));

            if (text.Length == 0)
                return text + digit;
           
            char last = text[^1];

            if (last == ')')
                return text;

            if (last != '0')
                return text + digit;
        
            if (text.Length == 1)
                return text + "," + digit;
        
            char beforeLast = text[^2];

            if (IsMathSign(beforeLast) || beforeLast == '(')
                return text + "," + digit;
        
            return text + digit;
        }

        public bool IsExpressionInside(string text)
        {
            if (text.Length < 3)
                return false;

            int i = text.Length - 1;
            while (i >= 0)
            {
                if (text[i] == '(')
                    return false;

                if ( (IsMathSign(text[i])) 
                    && (i < text.Length - 1) )
                {
                    if (char.IsDigit(text[i + 1]))
                        return true;
                }

                i--;
            }

            return false;
        }
        private bool IsMathSign(char c)
        {
            return (c == '+') || (c == '-')
                || (c == '*') || (c == '/') || (c == '^');
        }
        private bool IsParenthesis(char sign)
        {
            return (sign == '(') || (sign == ')');
        }
    }
}
