using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Code.OOP.Hinh
{
    internal class HinhVuong : HinhChuNhat
    {
        public HinhVuong(double canh) : base(canh, canh) { }
        
        public override void Draw()
        {
            Console.WriteLine($"Ve hinh vuong canh = {Dai}");
        }
    }
}
