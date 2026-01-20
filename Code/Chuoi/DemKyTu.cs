using System;
using System.Collections;

namespace Code.Chuoi
{ 
    internal class DemKyTu
    {
        public static void Run()
        {
            Console.Write("Nhap chuoi: ");
            string input = Console.ReadLine();

            Dictionary<char, int> counter = new Dictionary<char, int>();

            foreach (char c in input)
            {
                if (counter.ContainsKey(c))
                    counter[c]++;
                else
                    counter[c] = 1;
            }

            Console.WriteLine("\nSo lan xuat hien cua tung ky tu:");
            foreach (var item in counter)
            {
                Console.WriteLine($"'{item.Key}' : {item.Value}");
            }
        }
    }
}