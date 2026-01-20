using System;
using System.Text.RegularExpressions;

namespace Code.Chuoi.RegexChuoi
{
    internal class NgayThangNam
    {
        // \d{1,2}/\d{1,2}/\d{4}
        public static void Run()
        {
            Console.Write("Nhap chuoi: ");
            string input = Console.ReadLine();

            string pattern = @"\d{1,2}/\d{1,2}/\d{4}";
            MatchCollection matches = Regex.Matches(input, pattern);

            if (matches.Count > 0)
            {
                Console.WriteLine("\nCac ngay/thang/nam tim duoc:");
                foreach (Match m in matches)
                {
                    Console.WriteLine(m.Value);
                }
            }
            else
            {
                Console.WriteLine("Khong tim thay ngay/thang/nam trong chuoi.");
            }
        }
    }
}