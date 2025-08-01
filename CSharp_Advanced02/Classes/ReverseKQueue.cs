using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp_Advanced02.Classes
{
    internal class ReverseKQueue
    {
        public static Queue<int> ReverseFirstK(Queue<int> queue, int k)
        {
            Stack<int> stack = new Stack<int>();
            int queueSize = queue.Count;

            for (int i = 0; i < k; i++)
            {
                stack.Push(queue.Dequeue());
            }

            while (stack.Count > 0)
            {
                queue.Enqueue(stack.Pop());
            }

            int remaining = queueSize - k;
            for (int i = 0; i < remaining; i++)
            {
                queue.Enqueue(queue.Dequeue());
            }

            return queue;
        }
    }
}
