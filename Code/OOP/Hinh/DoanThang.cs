using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Code.OOP.Hinh
{
    internal class DoanThang : Hinh
    {
        public Diem A { get; set; }
        public Diem B { get; set; }

        public DoanThang(Diem a, Diem b)
        {
            A = a;
            B = b;
        }

        public override void Draw()
        {
            Console.WriteLine($"Ve doan thang tu diem ({A.X}, {A.Y}) den diem ({B.X}, {B.Y})");
        }
    }
}
