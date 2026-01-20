using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Code.OOP.Hinh
{
    internal class HinhThoi : Hinh
    {
        public double Canh { get; set; }

        public HinhThoi(double canh)
        {
            Canh = canh;
        }

        public override void Draw()
        {
            Console.WriteLine($"Ve hinh thoi canh = {Canh}");
        }
    }
}
