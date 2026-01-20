using System;
using System.Collections;

namespace Code.Chuoi
{
    internal class DemChuoiCon
    {
        public static void Run()
        {
            Console.Write("Nhap chuoi goc: ");
            string str = Console.ReadLine();

            Console.Write("Nhap chuoi con can dem: ");
            string sub = Console.ReadLine();

            List<int> positions = new List<int>();
            int index = 0;

            while ((index = str.IndexOf(sub, index)) != -1)
            {
                positions.Add(index);
                index += sub.Length;
            }

            Console.WriteLine("\nChuoi goc: " + str);
            Console.WriteLine("Chuoi con: " + sub);
            Console.WriteLine("So lan xuat hien: " + positions.Count);

            Console.Write("Vi tri xuat hien: ");
            foreach (int pos in positions)
            {
                Console.Write(pos + " ");
            }
        }
    }
}