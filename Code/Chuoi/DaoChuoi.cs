using System;

namespace Code.Chuoi
{
    internal class DaoChuoi
    {
        public static void Run()
        {
            Console.Write("Nhap chuoi: ");
            string input = Console.ReadLine();

            char[] chars = input.ToCharArray();
            Array.Reverse(chars);

            string reversed = new string(chars);

            Console.WriteLine("Chuoi sau khi dao nguoc: " + reversed);
        }
    }
}