using System;
using System.Collections;

namespace Code.TapHop
{
    internal class MyDic
    {
        public static void Run()
        {
            Dictionary<string, string> lopHoc = new Dictionary<string, string>();

            Console.WriteLine("Nhap thong tin 10 hoc vien:");

            for (int i = 0; i < 10; i++)
            {
                Console.Write($"\nHoc vien thu {i + 1}");

                Console.Write("\n  Nhap ma so hoc vien: ");
                string maSo = Console.ReadLine();

                // Tránh trùng khóa
                while (lopHoc.ContainsKey(maSo))
                {
                    Console.Write("  Ma so da ton tai, nhap lai: ");
                    maSo = Console.ReadLine();
                }

                Console.Write("  Nhap ten hoc vien: ");
                string ten = Console.ReadLine();

                lopHoc.Add(maSo, ten);
            }

            Console.WriteLine("\n=== TIM KIEM HOC VIEN ===");
            Console.Write("Nhap ma so hoc vien can tim: ");
            string searchKey = Console.ReadLine();

            if (lopHoc.ContainsKey(searchKey))
            {
                Console.WriteLine($"Ten hoc vien: {lopHoc[searchKey]}");
            }
            else
            {
                Console.WriteLine("Khong tim thay hoc vien co ma so nay!");
            }
        }
    }
}