using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp_Advanced02.Classes
{
    internal class StackCheck
    {
        public static void StackCh(Stack<int> nums, int value)
        {
            int length = nums.Count;
            int count = 0;
            bool found= false;
            foreach (int i in nums)
            {
                count++;
                if (i == value)
                {
                    Console.WriteLine($"Target was found successfully and the count = {count}");
                    found = true;
                    break;
                }
            }
            if (!found) Console.WriteLine("Target was not found");

        }
    }
}
