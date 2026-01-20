using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Code.OOP.Hinh
{
    internal class HinhTamGiac : Hinh
    {
        public Diem A { get; set; }
        public Diem B { get; set; }
        public Diem C { get; set; }
        public HinhTamGiac(Diem a, Diem b, Diem c)
        {
            A = a;
            B = b;
            C = c;
        }
        public override void Draw()
        {
            Console.WriteLine($"Ve hinh tam giac voi dinh A({A.X}, {A.Y}), B({B.X}, {B.Y}), C({C.X}, {C.Y})");
        }
    }
}
