using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Code.OOP.Hinh
{
    internal class TestHinh
    {
        public static void Run()
        {
            Hinh[] dsHinh =
            {
                new Diem(2, 3),
                new DoanThang(new Diem(1, 2), new Diem(3, 4)),
                new DuongTron(new Diem(5, 5), 10),
                new HinhChuNhat(4, 6),
                new HinhVuong(5),
                new HinhTamGiac(new Diem(0, 0), new Diem(4, 0), new Diem(2, 3)),
                new HinhBinhHanh(3, 6),
                new HinhThoi(4)
            };

            foreach (Hinh hinh in dsHinh)
            {
                // Đa hình
                hinh.Draw();
            }
        }
    }
}
