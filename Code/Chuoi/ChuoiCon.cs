using System;

namespace Code.Chuoi
{
    internal class ChuoiCon
    {
        public static void Run()
        {
            Console.Write("Nhap chuoi goc: ");
            string str = Console.ReadLine();

            Console.Write("Nhap chuoi con can tim: ");
            string sub = Console.ReadLine();

            int index = str.IndexOf(sub);

            if (index != -1)
            {
                Console.WriteLine($"Tim thay chuoi con tai vi tri: {index}");
            }
            else
            {
                Console.WriteLine("Khong tim thay chuoi con");
            }
        }
    }
}