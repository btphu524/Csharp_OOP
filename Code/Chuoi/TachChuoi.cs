using System;

namespace Code.Chuoi
{
    internal class TachChuoi
    {
        public static void Run()
        {
            Console.Write("Nhap chuoi: ");
            string input = Console.ReadLine();

            string[] words = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            Console.WriteLine("\nCac tu trong cau:");
            foreach (string word in words)
            {
                Console.WriteLine(word);
            }
        }
    }
}