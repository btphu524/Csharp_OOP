using System;
using System.Text;

namespace Test
{
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            QuanLySinhVien ql = new QuanLySinhVien();
            ql.Start();
            Console.ReadLine();
        }
    }
}