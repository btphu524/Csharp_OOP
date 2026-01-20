using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Code.OOP.Hinh
{
    internal class HinhBinhHanh : Hinh
    {
        public double Day { get; set; }
        public double ChieuCao { get; set; }

        public HinhBinhHanh(double day, double chieuCao)
        {
            Day = day;
            ChieuCao = chieuCao;
        }

        public override void Draw()
        {
            Console.WriteLine($"Ve hinh binh hanh day = {Day}, chieu cao = {ChieuCao}");
        }
    }
}
