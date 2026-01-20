using System;

namespace Code.Arrays
{
    internal class MinMaxArray2Chieu
    {
        public static void Run()
        {
            const int ROW = 3;
            const int COL = 4;

            int[,] arr = new int[ROW, COL];
            Random rd = new Random();

            for (int i = 0; i < ROW; i++)
            {
                for (int j = 0; j < COL; j++)
                {
                    arr[i, j] = rd.Next(-50, 51);
                }
            }

            Console.WriteLine("Mang 2 chieu:");
            PrintArray(arr, ROW, COL);

            int max = arr[0, 0];
            int min = arr[0, 0];

            for (int i = 0; i < ROW; i++)
            {
                for (int j = 0; j < COL; j++)
                {
                    if (arr[i, j] > max)
                        max = arr[i, j];
                    if (arr[i, j] < min)
                        min = arr[i, j];
                }
            }

            Console.WriteLine($"\nSo lon nhat: {max}");
            Console.WriteLine($"So nho nhat: {min}");
        }

        public static void PrintArray(int[,] arr, int row, int col)
        {
            for (int i = 0; i < row; i++)
            {
                for (int j = 0; j < col; j++)
                {
                    Console.Write($"{arr[i, j],5}");
                }
                Console.WriteLine();
            }
        }
    }
}