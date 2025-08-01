using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp_Advanced02.Classes
{
    internal class RemoveDuplicate
    {
        public static T[] removeD<T>(T[] array)
        {
            if (array == null) return Array.Empty<T>();

            List<T> result = new List<T>();

            foreach (T item in array)
            {
                bool seen = false;
                foreach (T c in result)
                {
                    if (EqualityComparer<T>.Default.Equals(c, item))
                    {
                        seen = true;
                        break;
                    }
                }

                if (!seen)
                {
                    result.Add(item); 
                }
            }

            return result.ToArray();
        }
    }
}
