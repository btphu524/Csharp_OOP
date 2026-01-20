using System;

namespace Code.Indexer
{
    internal class LopHoc
    {
        private string[] ds;
        private int sl;

        public int SL => sl;

        public LopHoc()
        {
            ds = new string[30];
            sl = 0;
        }

        // index
        public string this[int index]
        {
            get
            {
                if (index < 0 || index >= sl)
                    throw new IndexOutOfRangeException("Chi so khong hop le");
                return ds[index];
            }

            set
            {
                if (sl >= 30)
                    throw new Exception("Lop da du 30 hoc vien");
                ds[index] = value;
            }
        }

        public void ThemHocVien(string ten)
        {
            if (sl >= 30)
                throw new Exception("Lop da du 30 hoc vien");
            ds[sl] = ten;
            sl++;
        }

        public static void Run()
        {
            LopHoc lop = new LopHoc();

            Console.Write("Nhap so hoc vien: ");
            int n = int.Parse(Console.ReadLine());

            for (int i = 0; i < n; i++)
            {
                Console.Write($"Nhap ten hoc vien thu {i + 1}: ");
                string ten = Console.ReadLine();
                lop.ThemHocVien(ten);
            }

            Console.WriteLine("\nDanh sach hoc vien:");
            for (int i = 0; i < lop.SL; i++)
            {
                Console.WriteLine($"{i + 1}. {lop[i]}");
            }
        }
    }
}