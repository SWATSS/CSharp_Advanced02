using CSharp_Advanced02.Classes;
using System;
using System.Collections;

namespace CSharp_Advanced02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 1. Given an array  consists of  numbers with size N and number of queries, in each query you will be given an integer X, and you should print how many numbers in array that is greater than  X.
            //Console.Write("Please Enter Arry Size: ");
            //int.TryParse(Console.ReadLine(), out int s);
            //Console.Write("Please Enter Number Of Queries: ");
            //int.TryParse(Console.ReadLine(), out int q);
            //int[] nums = new int[s];
            //Console.Clear();

            //Console.WriteLine("Please Enter Arry Values: ");
            //for (int i = 0; i < s; i++)
            //{
            //    Console.Write($"Arry {i + 1} : ");
            //    int.TryParse(Console.ReadLine(), out int v);
            //    nums[i] = v;
            //}
            //Console.Clear();

            //for (int i = 0; i < q; i++)
            //{
            //    Console.Write("Enter Number To Check: ");
            //    int.TryParse(Console.ReadLine(), out int X);
            //    int count = 0;
            //    for (int j = 0; j < s; j++)
            //    {
            //        if (nums[j] > X) count++;
            //    }
            //    Console.WriteLine(count);
            //} 
            #endregion

            #region 2. Given a number N and an array of N numbers. Determine if it's palindrome or not.
            //Console.Write("Size Of Arry: ");
            //int.TryParse(Console.ReadLine(), out var s);
            //int[] numbers = new int[s];
            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    Console.Write($"Numbers[{i + 1}]: ");
            //    int.TryParse(Console.ReadLine(), out var v);
            //    numbers[i] = v;
            //}

            //bool isPalindrom = true;
            //for (int i = 0; i < numbers.Length / 2; i++)
            //{
            //    if (numbers[i] != numbers[numbers.Length - i - 1])
            //    {
            //        isPalindrom = false;
            //        break;
            //    }
            //}
            //Console.WriteLine();
            //Console.WriteLine(isPalindrom ? "Yes" : "No");
            #endregion

            #region 3. Given a Queue, implement a function to reverse the elements of a queue using a stack.
            //Queue<int> queue = new Queue<int>();
            //Console.Write("Enter Numbers Of Elements in Queue: ");
            //int.TryParse(Console.ReadLine(), out int q);
            //for (int i = 0; i < q; i++)
            //{
            //    Console.Write($"{i + 1}: ");
            //    int.TryParse(Console.ReadLine(), out int v);
            //    queue.Enqueue(v);
            //}
            //ReverseQueue.reverseQueue(queue);
            //foreach (int i in queue)
            //{
            //    Console.Write(i + ",");
            //} 
            #endregion

            #region 4. Given a Stack, implement a function to check if a string of parentheses is balanced using a stack.
            //Console.Write("Enter Parentheses to Check: ");
            //string s = Console.ReadLine();
            //string isBalanced = Parentheses.IsBalanced(s) ? "Balanced" : "Is not Balanced";
            //Console.Clear();
            //Console.WriteLine(isBalanced); 
            #endregion

            #region 5. Given an array, implement a function to remove duplicate elements from an array.
            //int[] nums = { 1, 2, 2, 3, 1, 4 };
            //int[] numsAfter = RemoveDuplicate.removeD(nums);
            //foreach (int n in numsAfter)
            //{
            //    Console.WriteLine(n);
            //} 
            #endregion

            #region 6. Given an array list , implement a function to remove all odd numbers from it.
            //int[] nums = { 1, 2, 3, 4, 5, 6 };
            //int[] evens = RemoveOdd.OddRemove(nums);
            //foreach (int n in evens)
            //{
            //    Console.WriteLine(n);
            //}             
            #endregion

            #region 7. Implement a queue that can hold different data types. 
            //Queue<object> queue = new Queue<object>();
            //queue.Enqueue(1);
            //queue.Enqueue("Apple");
            //queue.Enqueue(5.28);
            //foreach (var item in queue)
            //{
            //    Console.WriteLine(item);
            //} 
            #endregion

            #region 8. Create a function that pushes a series of integers onto a stack. 
            //Stack<int> numbers = new Stack<int>(new int[] { 10, 20, 30, 40, 50, 60, 70 });
            //StackCheck.StackCh(numbers, 30); 
            #endregion

            #region 9. Given two arrays, find their intersection. Each element in the result should appear as many times as it shows in both arrays.
            //Console.Write("Enter size of first array: ");
            //int.TryParse(Console.ReadLine(), out int s1);
            //List<int> list1 = new List<int>();

            //Console.Write("Enter size of second array: ");
            //int.TryParse(Console.ReadLine(), out int s2);
            //List<int> list2 = new List<int>();

            //Console.Clear();

            //Console.WriteLine("Set Values Of First Arry: ");
            //for (int i = 0; i < s1; i++)
            //{
            //    Console.Write($"{i + 1}: ");
            //    int.TryParse(Console.ReadLine(), out int v);
            //    list1.Add(v);
            //}
            //Console.Clear();
            //Console.WriteLine("Set Values Of Second Arry: ");
            //for (int i = 0; i < s2; i++)
            //{
            //    Console.Write($"{i + 1}: ");
            //    int.TryParse(Console.ReadLine(), out int v);
            //    list2.Add(v);
            //}

            //List<int> result = new List<int>();
            //foreach (int num in list1)
            //{
            //    if(list2.Contains(num))
            //    {
            //        result.Add(num);
            //        list2.Remove(num);
            //    }
            //}
            //foreach (int num in result)
            //{
            //    Console.Write(num);
            //    Console.Write(',');
            //} 
            #endregion

            #region 10. Given an ArrayList of integers and a target sum, find if there is a contiguous sub list that sums up to the target.
            //ArrayList array = new ArrayList();
            //Console.WriteLine("Size of Arry: ");
            //int.TryParse(Console.ReadLine(), out int s1);
            //Console.WriteLine("Set Values Of Arry: ");
            //for (int i = 0; i < s1; i++)
            //{
            //    Console.Write($"{i + 1}: ");
            //    int.TryParse(Console.ReadLine(), out int v);
            //    array.Add(v);
            //}

            //Console.Clear();

            //Console.Write("Enter the target sum: ");
            //int.TryParse(Console.ReadLine(), out int value);

            //bool found = false;

            //for (int start = 0; start < array.Count; start++)
            //{
            //    int sum = 0;
            //    ArrayList subList = new ArrayList();

            //    for (int end = start; end < array.Count; end++)
            //    {
            //        int current = (int)array[end];
            //        sum += current;
            //        subList.Add(current);

            //        if (sum == value)
            //        {
            //            for (int i = 0; i < subList.Count; i++)
            //            {
            //                Console.Write(subList[i]);
            //                if (i < subList.Count - 1) Console.Write(", ");
            //            }
            //            Console.WriteLine("]");
            //            found = true;
            //            break;
            //        }
            //        else if (sum > value)
            //        {
            //            break;
            //        }
            //    }

            //    if (found)
            //        break;
            //}

            //if (!found)
            //    Console.WriteLine("No Sublist Found With the Target Sum.");
            #endregion

            #region 11. Given a queue reverse first K elements of a queue, keeping the remaining elements in the same order
            Queue<int> q = new Queue<int>(new int[] { 1, 2, 3, 4, 5 });
            Queue<int> result = ReverseKQueue.ReverseFirstK(q, 3);
            Console.Write('[');
            for (int i = 0; i < q.Capacity; i++)
            {
                Console.Write(i);
                if (i + 1 != q.Count) Console.Write(',');
            }
            Console.Write(']');
            #endregion

        }
    }
}
