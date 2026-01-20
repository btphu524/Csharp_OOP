using System;

namespace Code.NapChongToanTu.Diem
{
    internal class Diem2D
    {
        public double X { get; set; }
        public double Y { get; set; }

        public Diem2D(double x, double y)
        {
            X = x;
            Y = y;
        }

        // +
        public static Diem2D operator +(Diem2D a, Diem2D b)
        {
            return new Diem2D(a.X + b.X, a.Y + b.Y);
        }

        // -
        public static Diem2D operator -(Diem2D a, Diem2D b)
        {
            return new Diem2D(a.X - b.X, a.Y - b.Y);
        }

        // *
        public static Diem2D operator *(Diem2D a, double k)
        {
            return new Diem2D(a.X * k, a.Y * k);
        }

        public static Diem2D operator *(double k, Diem2D a)
        {
            return a * k;
        }

        // /
        public static Diem2D operator /(Diem2D a, double k)
        {
            return new Diem2D(a.X / k, a.Y / k);
        }

        public override string ToString()
        {
            return $"({X}, {Y})";
        }
    }
}
