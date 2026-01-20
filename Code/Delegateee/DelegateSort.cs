using System;

namespace Code.Delegateee
{
    internal class DelegateSort
    {
        delegate bool Compare(int a, int b);

        static void Sort(int[] arr, Compare comp)
        {
            for (int i = 0; i < arr.Length - 1; i++)
            {
                for (int j = i + 1; j < arr.Length; j++)
                {
                    if (comp(arr[i], arr[j]))
                    {
                        int temp = arr[i];
                        arr[i] = arr[j];
                        arr[j] = temp;
                    }
                }
            }
        }

        static bool Ascending(int a, int b)
        {
            return a > b;
        }

        static bool Descending(int a, int b)
        {
            return a < b;
        }

        static void PrintArray(int[] arr)
        {
            foreach (int x in arr)
                Console.Write(x + " ");
            Console.WriteLine();
        }

        public static void Run()
        {
            int[] arr = { 5, 2, 9, 1, 7 };

            Console.WriteLine("Mang ban dau:");
            PrintArray(arr);

            // Sắp xếp tăng dần
            Sort(arr, Ascending);
            Console.WriteLine("\nSap xep tang dan:");
            PrintArray(arr);

            // Sắp xếp giảm dần
            Sort(arr, Descending);
            Console.WriteLine("\nSap xep giam dan:");
            PrintArray(arr);
        }
    }
}