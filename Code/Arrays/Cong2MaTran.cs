using System;

namespace Code.Arrays
{
    internal class Cong2MaTran
    {
        public static void Run()
        {
            Console.Write("Nhap so dong n: ");
            int n = int.Parse(Console.ReadLine());

            Console.Write("Nhap so cot m: ");
            int m = int.Parse(Console.ReadLine());

            int[,] A = new int[n, m];
            int[,] B = new int[n, m];
            int[,] C = new int[n, m];

            Random rd = new Random();

            // Phát sinh ma trận A và B
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    A[i, j] = rd.Next(-10, 11);
                    B[i, j] = rd.Next(-10, 11);
                }
            }

            // Cộng ma trận
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    C[i, j] = A[i, j] + B[i, j];
                }
            }

            Console.WriteLine("\nMa tran A:");
            PrintArray(A, n, m);

            Console.WriteLine("\nMa tran B:");
            PrintArray(B, n, m);

            Console.WriteLine("\nMa tran tong C = A + B:");
            PrintArray(C, n, m);
        }

        public static void PrintArray(int[,] arr, int n, int m)
        {
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    Console.Write($"{arr[i, j],5}");
                }
                Console.WriteLine();
            }
        }
    }
}