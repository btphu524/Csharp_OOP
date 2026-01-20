using System;

namespace Code.NapChongToanTu.SoPhuc
{
    internal class TestSoPhuc
    {
        public static void Run()
        {
            SoPhuc A = new SoPhuc(2, 3); // 2 + 3i
            SoPhuc B = new SoPhuc(4, -1); // 4 - 1i
            SoPhuc C = A + B;
            SoPhuc D = A - B;
            SoPhuc E = A * B;
            SoPhuc F = A / B;
            Console.WriteLine("A = " + A);
            Console.WriteLine("B = " + B);
            Console.WriteLine("A + B = " + C);
            Console.WriteLine("A - B = " + D);
            Console.WriteLine("A * B = " + E);
            Console.WriteLine("A / B = " + F);
        }
    }
}