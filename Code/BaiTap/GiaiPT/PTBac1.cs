using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Code.BaiTap.GiaiPT
{
    internal class PTBac1
    {
        public static void Run()
        {
            Console.Write("Nhap a: ");
            double a;
            while (!double.TryParse(Console.ReadLine(), out a))
            {
                Console.Write("Nhap sai, vui long nhap lai a: ");
            }

            Console.Write("Nhap b: ");
            double b;
            while (!double.TryParse(Console.ReadLine(), out b))
            {
                Console.Write("Nhap sai, vui long nhap lai b: ");
            }

            if (a == 0)
            {
                if (b == 0)
                    Console.WriteLine("Phuong trinh vo so nghiem");
                else
                    Console.WriteLine("Phuong trinh vo nghiem");
            }
            else
            {
                double x = -b / a;
                Console.WriteLine($"Phuong trinh co nghiem x = {x}");
            }
        }
    }
}
