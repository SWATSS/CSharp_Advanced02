using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp_Advanced02.Classes
{
    internal class RemoveOdd
    {
        public static int[] OddRemove(int[] array)
        {
            if (array == null) return Array.Empty<int>();

            List<int> result = new List<int>();

            foreach (int v in array)
            {
                if (v % 2 == 0)
                {
                    result.Add(v);
                }
            }
            return result.ToArray();
        }
    }
}
