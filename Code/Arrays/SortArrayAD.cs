using System;
using System.Collections.Generic;

namespace Code.Arrays
{
    internal class SortArrayAD
    {
        public static void Run()
        {
            Console.Write("Nhap so phan tu cua mang: ");
            int n;
            while (!int.TryParse(Console.ReadLine(), out n) || n <= 0)
            {
                Console.Write("Nhap sai, vui long nhap lai: ");
            }
            int[] arrInt = new int[n];
            Random rd = new Random();

            for (int i = 0; i < n; i++)
            {
                arrInt[i] = rd.Next(-20, 21);
            }

            Console.Write("\nMang ban dau: ");
            PrintArray(arrInt);

            // Tách mảng
            List<int> am = new List<int>();
            List<int> duong = new List<int>();
            List<int> zero = new List<int>();

            foreach (int x in arrInt)
            {
                if (x < 0)
                    am.Add(x);
                else if (x > 0)
                    duong.Add(x);
                else
                    zero.Add(x);
            }

            am.Sort(); // âm tăng dần
            duong.Sort();
            duong.Reverse(); // dương giảm dần

            List<int> result = new List<int>();
            result.AddRange(am);
            result.AddRange(zero);
            result.AddRange(duong);

            Console.WriteLine("\nMang sau khi sap xep:");
            PrintArray(result.ToArray());
        }

        public static void PrintArray(int[] arr)
        {
            foreach (int x in arr)
            {
                Console.Write(x + " ");
            }
            Console.WriteLine();
        }
    }
}