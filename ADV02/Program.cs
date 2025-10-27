using System.Collections;

namespace ADV02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q01
            //int[] numbers = { 1, 4, 5, 2, 9, 6, 3, 7, 8, 10 };
            //optimised(numbers);

            //foreach (var item in numbers)
            //{
            //    Console.WriteLine( item);
            //}
            #endregion
            #region Q02
            //ArrayList list = new ArrayList() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            //ReverseArrayList(list);
            //foreach (var item in list)
            //{
            //    Console.WriteLine( item );
            //}
            #endregion
            #region Q03
            //int[] arr = {11,5,3 };
            //int[] query = { 1, 5, 13 };

            //foreach (var x in query)
            //{
            //    int count = 0;
            //    foreach (var num in arr)
            //    {
            //        if (num > x) count++;
            //    }
            //    Console.WriteLine( $"Count {x} = {count }");
            //}
            #endregion
            #region Q04
            //int[] palind = { 1, 3,2,3,1 };
            //bool x = IsPalindrome(palind);
            //Console.WriteLine( x);
            #endregion
            #region Q06
            //string str = "[()]{ }";
            //if (IsBalanced (str)) Console.WriteLine( "balanced");
            //else Console.WriteLine( "nor balanced");
            #endregion
            #region Q07
            //int[] arr = { 1, 2, 2, 3, 1, 4 };
            //int[] result = RemoveDuplicates(arr);
            //foreach (var item in result)
            //{
            //    Console.WriteLine( item);
            //}
            #endregion
            #region Q08
            //ArrayList numbers = new ArrayList() { 1, 2, 3, 4, 5, 6 };
            //RemoveOddNumbers(numbers);
            //foreach (var item in numbers)
            //{
            //    Console.WriteLine( item);
            //}
            #endregion
            #region Q09
            //Queue<object> queue = new Queue<object>();

            //queue.Enqueue(1);
            //queue.Enqueue("Apple");
            //queue.Enqueue(5.28);

            //Console.WriteLine("Queue elements:");
            //foreach (var item in queue)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #region Q010
            //Stack<int> stack = new Stack<int>();
            //stack.Push(10);
            //stack.Push(20);
            //stack.Push(30);
            //stack.Push(40);
            //stack.Push(50);

            //Console.Write("Enter target number: ");
            //int target = int.Parse(Console.ReadLine());

            //SearchInStack(stack, target);
            #endregion
            #region Q011
            //int[] arr1 = { 1, 2, 3, 4, 4 };
            //int[] arr2 = { 10, 4, 4 };

            //var result = GetIntersection(arr1, arr2);
            #endregion
            #region Q012
            //ArrayList list = new ArrayList() { 1, 2, 3, 7, 5 };
            //int target = 12;

            //FindSubList(list, target);
            #endregion
            #region Q013
            //Queue<int> q = new Queue<int>(new int[] { 1, 2, 3, 4, 5 });
            //int k = 3;
            #endregion

        }
        #region task01
        //public static void optimised(int[] arr)
        //{

        //    for (int i = 0; i<arr.Length-1; i++)
        //    {
        //        bool swapped = false;
        //        for (int j = 0; j < arr.Length - i - 1; j++)
        //        {
        //            if (arr[j] > arr[j + 1])
        //            {
        //                int temp = arr[j];
        //                arr[j] = arr[j + 1];
        //                arr[j + 1] = temp;
        //                swapped = true;
        //            }
        //        }
        //    }
        //}
        #endregion
        #region task02
        //public static void ReverseArrayList(ArrayList list)
        //{
        //    int left = 0;
        //    int right = list.Count-1;
        //    object temp = list[left];
        //    list[left] = list[right];
        //    list[right] = temp;

        //    left++;
        //    right--;
        //}
        #endregion
        #region task04
        //public static bool IsPalindrome(int[] arr)
        //{
        //    int left = 0;
        //    int right = arr.Length - 1;
        //    while (left <right)
        //    {
        //        if (arr[left] == arr[right])
        //        {
        //            return true;
        //        }
        //        left++;
        //        right--;
        //    }return false;
        //}
        #endregion
        #region task05
        //public  static void ReversQueue(Queue <int> q)
        // {
        //     Stack<int> s = new Stack<int>();
        //     while (q.Count > 0)
        //     {
        //         s.Push(q.Dequeue());
        //     }
        //     while (s.Count > 0)
        //     {
        //         q.Enqueue(s.Pop());
        //     }
        #endregion
        #region task06
        //public static bool IsBalanced(string str)
        //{
        //    Stack<char> stack = new Stack<char>();
        //    foreach (var ch in str)
        //    {
        //        if (ch == '(' || ch == '{' || ch == '[') stack.Push(ch);
        //        else if (ch == ')' || ch == '}' || ch == ']')
        //        {
        //            if (stack.Count == 0) return false;

        //            char top = stack.Pop();
        //            if ((ch == ')' && top != '(') ||
        //                (ch == '}' && top != '{') ||
        //                (ch == ']' && top != '['))
        //                return false;


        //        }
        //    }
        //    return stack.Count == 0;
        //}
        #endregion
        #region task07
        //public static int[] RemoveDuplicates(int[] arr)
        //{
        //    List<int> unique = new List<int>();

        //    foreach (int num in arr)
        //    {
        //        if (!unique.Contains(num)) // لو الرقم مش موجود
        //            unique.Add(num);        // ضيفه مرة واحدة
        //    }

        //    return unique.ToArray();
        //}
        #endregion
        #region task08
        //public static void RemoveOddNumbers(ArrayList list)
        //{
        //    for (int i = list.Count - 1; i >= 0; i--) 
        //    {
        //        int num = (int)list[i];

        //        if (num % 2 != 0) 
        //            list.RemoveAt(i);
        //    }
        //}
        #endregion
        #region task010
        //public static void SearchInStack(Stack<int> stack, int target)
        //{
        //    int count = 0;
        //    bool found = false;

        //    foreach (int num in stack)
        //    {
        //        count++;
        //        if (num == target)
        //        {
        //            found = true;
        //            Console.WriteLine($"Target was found successfully and the count = {count}");
        //            break;
        //        }
        //    }

        //    if (!found)
        //        Console.WriteLine("Target was not found");
        //}
        #endregion
        #region task011
        //public static List<int> GetIntersection(int[] arr1, int[] arr2)
        //{
        //    List<int> result = new List<int>();
        //    List<int> list2 = new List<int>(arr2);

        //    foreach (int num in arr1)
        //    {
        //        if (list2.Contains(num))
        //        {
        //            result.Add(num);
        //            list2.Remove(num); 
        //        }
        //    }

        //    return result;
        //}
        #endregion
        #region task012
        //public static void FindSubList(ArrayList list, int target)
        //{
        //    for (int start = 0; start < list.Count; start++)
        //    {
        //        int sum = 0;
        //        ArrayList subList = new ArrayList();

        //        for (int end = start; end < list.Count; end++)
        //        {
        //            sum += (int)list[end];
        //            subList.Add(list[end]);

        //            if (sum == target)
        //            {
        //                Console.WriteLine("Sublist: [" + string.Join(", ", subList.ToArray()) + "]");
        //                return;
        //            }
        //            else if (sum > target)
        //                break;
        //        }
        //    }

        //    Console.WriteLine("No sublist found");
        //}
        #endregion
        #region task013
      //public   static void ReverseFirstK(Queue<int> q, int k)
      //  {
      //      Stack<int> s = new Stack<int>();

            
      //      for (int i = 0; i < k; i++)
      //      {
      //          s.Push(q.Dequeue());
      //      }

      //      while (s.Count > 0)
      //      {
      //          q.Enqueue(s.Pop());
      //      }

           
      //      int remaining = q.Count - k;
      //      for (int i = 0; i < remaining; i++)
      //      {
      //          q.Enqueue(q.Dequeue());
      //      }
      //  }
        #endregion




    }
}




