using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Code.BaiTap.GiaiPT
{
    internal class PTBac2
    {
        // Fields
        private double _a, _b, _c;

        // Poperties
        public double A
        {
            get { return _a; }
            set { _a = value; }
        }

        public double B
        {
            get { return _b; }
            set { _b = value; }
        }

        public double C
        {
            get { return _c; }
            set { _c = value; }
        }

        public double? X1 { get; private set; }
        public double? X2 { get; private set; }

        // Constructor
        public PTBac2(double a, double b, double c)
        {
            _a = a;
            _b = b;
            _c = c;
        }

        public void Giai()
        {
            if (_a == 0)
            {
                if (_b == 0)
                {
                    X1 = null;
                    X2 = null;
                    Console.WriteLine("Phuong trinh vo so nghiem");
                }
                else
                {
                    X1 = X2 = _c / _b;
                    Console.WriteLine($"Phuong trinh bac 1 co nghiem duy nhat x = {X1}");
                }
                return;
            }

            double delta = _b * _b - 4 * _a * _c;
            
            if (delta < 0)
            {
                // Vô nghiệm
                X1 = null;
                X2 = null;
                Console.WriteLine("Phuong trinh vo nghiem");
            }
            else if (delta == 0)
            {
                // Nghiệm kép
                X1 = X2 = -_b / (2 * _a);
                Console.WriteLine($"Phuong trinh co nghiem kep x1 = x2 = {X1}");
            }
            else
            {
                // Hai nghiệm phân biệt
                X1 = (-_b + Math.Sqrt(delta)) / (2 * _a);
                X2 = (-_b - Math.Sqrt(delta)) / (2 * _a);
                Console.WriteLine($"Phuong trinh co hai nghiem phan biet:");
                Console.WriteLine($"x1 = {X1}");
                Console.WriteLine($"x2 = {X2}");
            }
        }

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

            Console.Write("Nhap c: ");
            double c;
            while (!double.TryParse(Console.ReadLine(), out c))
            {
                Console.Write("Nhap sai, vui long nhap lai c: ");
            }

            PTBac2 pt = new PTBac2(a, b, c);
            pt.Giai();
        }
    }
}
