using System;

namespace Code.NapChongToanTu.SoPhuc
{
    internal class SoPhuc
    {
        public double Thuc { get; set; }
        public double Ao { get; set; }

        public SoPhuc(double thuc, double ao)
        {
            Thuc = thuc;
            Ao = ao;
        }

        // +
        public static SoPhuc operator +(SoPhuc a, SoPhuc b)
        {
            return new SoPhuc(a.Thuc + b.Thuc, a.Ao + b.Ao);
        }

        // -
        public static SoPhuc operator -(SoPhuc a, SoPhuc b)
        {
            return new SoPhuc(a.Thuc - b.Thuc, a.Ao - b.Ao);
        }

        // *
        public static SoPhuc operator *(SoPhuc a, SoPhuc b)
        {
            return new SoPhuc(a.Thuc * b.Thuc - a.Ao * b.Ao, a.Thuc * b.Ao + a.Ao * b.Thuc);
        }

        // /
        public static SoPhuc operator /(SoPhuc a, SoPhuc b)
        {
            double Mau = b.Thuc * b.Thuc + b.Ao * b.Ao;
            if (Mau == 0)
            {
                throw new DivideByZeroException("Mẫu số không được bằng 0.");
            }
            return new SoPhuc((a.Thuc * b.Thuc + a.Ao * b.Ao) / Mau,
                             (a.Ao * b.Thuc - a.Thuc * b.Ao) / Mau);
        }

        public override string ToString()
        {
            if (Ao >= 0)
            {
                return $"{Thuc} + {Ao}i";
            }
            else
            {
                return $"{Thuc} - {-Ao}i";
            }
        }
    }
}