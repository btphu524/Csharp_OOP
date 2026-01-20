using System;

namespace Code.NapChongToanTu.Diem
{
    internal class TestDiem2D
    {
        public static void Run()
        {
            Diem2D A = new Diem2D(2, 3);
            Diem2D B = new Diem2D(4, 1);

            Diem2D C = A + B;
            Diem2D D = A - B;
            Diem2D E = A * 2;
            Diem2D F = A / 2;

            Console.WriteLine("A = " + A);
            Console.WriteLine("B = " + B);
            Console.WriteLine("A + B = " + C);
            Console.WriteLine("A - B = " + D);
            Console.WriteLine("A * 2 = " + E);
            Console.WriteLine("A / 2 = " + F);
        }
    }
}

