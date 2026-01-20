using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Code.OOP.Hinh
{
    internal class Diem : Hinh
    {
        public double X { get; set; }
        public double Y { get; set; }

        public Diem(double x, double y)
        {
            X = x;
            Y = y;
        }

        public override void Draw()
        {
            Console.WriteLine($"Ve diem tai {X}, {Y}");
        }
    }
}
