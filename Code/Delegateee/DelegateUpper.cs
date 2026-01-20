using System;

namespace Code.Delegateee
{
    internal class DelegateUpper
    {
        delegate string StringProcessor(string str);

        static string ProcessString(string str, StringProcessor processor)
        {
            return processor(str);
        }

        static string ToUpperCase(string str)
        {
            return str.ToUpper();
        }

        public static void Run()
        {
            string text = "Xin chao delegate C#";

            Console.WriteLine("Chuoi ban dau:");
            Console.WriteLine(text);

            // Sử dụng delegate
            string result = ProcessString(text, ToUpperCase);

            Console.WriteLine("\nChuoi sau khi chuyen:");
            Console.WriteLine(result);
        }
    }
}