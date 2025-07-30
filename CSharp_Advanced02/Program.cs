namespace CSharp_Advanced02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 1. Given an array  consists of  numbers with size N and number of queries, in each query you will be given an integer X, and you should print how many numbers in array that is greater than  X.
            Console.Write("Please Enter Arry Size: ");
            int.TryParse(Console.ReadLine(), out int s);
            Console.Write("Please Enter Number Of Queries: ");
            int.TryParse(Console.ReadLine(), out int q);
            int[] nums = new int[s];
            Console.Clear();

            Console.WriteLine("Please Enter Arry Values: ");
            for (int i = 0; i < s; i++)
            {
                Console.Write($"Arry {i + 1} : ");
                int.TryParse(Console.ReadLine(), out int v);
                nums[i] = v;
            }
            Console.Clear();

            for (int i = 0; i < q; i++)
            {
                Console.Write("Enter Number To Check: ");
                int.TryParse(Console.ReadLine(), out int X);
                int count = 0;
                for (int j = 0; j < s; j++)
                {
                    if (nums[j] > X) count++;
                }
                Console.WriteLine(count);
            } 
            #endregion

        }
    }
}
