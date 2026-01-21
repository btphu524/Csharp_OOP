using System;
using System.IO;

namespace Code.Fileee
{
    internal class WriteFileArrayBinary
    {
        public static void Run()
        {
            Console.Write("Nhap so phan tu cua mang: ");
            int n = int.Parse(Console.ReadLine());

            int[] arr = new int[n];

            for (int i = 0; i < n; i++)
            {
                Console.Write($"Nhap arr[{i}]: ");
                arr[i] = int.Parse(Console.ReadLine());
            }

            Array.Sort(arr);

            Console.WriteLine("\nMang sau khi sap xep tang dan:");
            foreach (int x in arr)
                Console.Write(x + " ");

            // Ghi mảng vào file nhị phân
            string fileName = "E:\\Documents\\InternDev\\C#\\Code\\Code\\Fileee\\numbers.dat";

            using (FileStream fs = new FileStream(fileName, FileMode.Create))
            using (BinaryWriter writer = new BinaryWriter(fs))
            {
                // Ghi số phần tử
                writer.Write(n);

                // Ghi từng phần tử
                foreach (int x in arr)
                {
                    writer.Write(x);
                }
            }

            Console.WriteLine("\n\nDa luu mang vao file nhi phan: " + fileName);
        }
    }
}
