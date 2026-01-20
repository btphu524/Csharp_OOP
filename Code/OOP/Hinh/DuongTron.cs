using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Code.OOP.Hinh
{
    internal class DuongTron : Hinh
    {
        public Diem Tam { get; set; }
        public double BanKinh { get; set; }
        public DuongTron(Diem tam, double banKinh)
        {
            Tam = tam;
            BanKinh = banKinh;
        }
        public override void Draw()
        {
            Console.WriteLine($"Ve duong tron tam ({Tam.X}, {Tam.Y}) ban kinh R = {BanKinh}");
        }
    }
}
