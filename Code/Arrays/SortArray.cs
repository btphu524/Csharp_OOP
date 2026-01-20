using System;

namespace Code.Arrays
{
    internal class SortArray
    {
        public static void Run()
        {
            Console.Write("Nhap so phan tu cua mang: ");
            int n;
            while (!int.TryParse(Console.ReadLine(), out n))
            {
                Console.Write("Nhap sai, vui long nhap lai: ");
            }
            int[] arrInt = new int[n];
            Random rd = new Random();

            for (int i=0; i<n; i++)
            {
                arrInt[i] = rd.Next(0, 100);
            }

            Console.Write("\nMang ban dau: ");
            PrintArray(arrInt);

            // Sắp xếp tăng dần
            int[] tangDan = (int[])arrInt.Clone();
            Array.Sort(tangDan);

            Console.Write("\nMang tang dan: ");
            PrintArray(tangDan);

            // Sắp xếp giảm dần
            int[] giamDan = (int[])arrInt.Clone();
            Array.Sort(giamDan);
            Array.Reverse(giamDan);

            Console.Write("\nMang giam dan: ");
            PrintArray(giamDan);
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