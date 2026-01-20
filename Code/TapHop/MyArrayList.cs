using System;
using System.Collections;

namespace Code.TapHop
{
    internal class MyArrayList
    {
        public static void Run()
        {
            ArrayList arr = new ArrayList();

            while (true)
            {
                Console.Write("Nhap mot so (nhap q de dung): ");
                string input = Console.ReadLine();

                if (input.ToLower() == "q")
                    break;

                if (int.TryParse(input, out int value))
                {
                    arr.Add(value);
                }
                else
                {
                    Console.WriteLine("Gia tri khong hop le!");
                }
            }

            Console.WriteLine("\nCac phan tu trong mang:");
            foreach (var item in arr)
            {
                Console.Write(item + " ");
            }

            Console.WriteLine("\n\nCount = " + arr.Count);
            Console.WriteLine("Capacity = " + arr.Capacity);
        }
    }
}