using System;
using System.Collections.Generic;

namespace CSharp_Advanced02.Classes
{
    internal class Parentheses
    {
        public static bool IsBalanced(string p)
        {
            if (p == null) return false;
            p = p.Replace(" ", "");

            Stack<char> stack = new Stack<char>();

            foreach (char c in p)
            {
                if (c == '(' || c == '{' || c == '[')
                {
                    stack.Push(c);
                }
                else if (c == ')' || c == '}' || c == ']')
                {
                    if (stack.Count == 0) return false;

                    char c1 = stack.Peek();
                    if ((c1 == '(' && c == ')') || (c1 == '{' && c == '}') || (c1 == '[' && c == ']'))
                    {
                        stack.Pop();
                    }
                    else
                    {
                        return false;
                    }
                }
            }

            return stack.Count == 0;
        }
    }
}
