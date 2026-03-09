using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test
{
    internal class SinhVien
    {
        private static int AUTO_ID = 1;

        private int _id;
        private string ten;
        private string gioiTinh;
        private int tuoi;
        private float dToan;
        private float dLy;
        private float dHoa;
        private float dTB;
        private string hocLuc;

        public int Id => _id;

        public string Ten
        {
            get => ten;
            set => ten = value;
        }

        public string GioiTinh
        {
            get => gioiTinh;
            set => gioiTinh = value;
        }

        public int Tuoi
        {
            get => tuoi;
            set => tuoi = value;
        }

        public float DToan
        {
            get => dToan;
            set => dToan = value;
        }

        public float DLy
        {
            get => dLy;
            set => dLy = value;
        }

        public float DHoa
        {
            get => dHoa;
            set => dHoa = value;
        }

        public float DTB => dTB;

        public string HocLuc => hocLuc;

        public SinhVien(string ten, string gioiTinh, int tuoi, float dToan, float dLy, float dHoa)
        {
            _id = AUTO_ID++;
            this.ten = ten;
            this.gioiTinh = gioiTinh;
            this.tuoi = tuoi;
            this.dToan = dToan;
            this.dLy = dLy;
            this.dHoa = dHoa;
            this.dTB = (dToan + dLy + dHoa) / 3;
            this.hocLuc = (this.dTB >= 8) ? "Giỏi" : (this.dTB >= 6.5) ? "Khá" : (this.dTB >= 5) ? "Trung Bình" : "Yếu";
        }

        public void CapNhatTT()
        {
            this.dTB = (dToan + dLy + dHoa) / 3;
            this.hocLuc = (this.dTB >= 8) ? "Giỏi" : (this.dTB >= 6.5) ? "Khá" : (this.dTB >= 5) ? "Trung Bình" : "Yếu";
        }

        public void HienThi()
        {
            Console.WriteLine("---------------------------");
            Console.WriteLine($"ID: {Id}");
            Console.WriteLine($"Tên: {Ten}");
            Console.WriteLine($"Giới tính: {GioiTinh}");
            Console.WriteLine($"Tuổi: {Tuoi}");
            Console.WriteLine($"Toán: {DToan}, Lý: {DLy}, Hóa: {DHoa}");
            Console.WriteLine($"Điểm TB: {DTB:F2}");
            Console.WriteLine($"Học lực: {HocLuc}");
            Console.WriteLine("---------------------------");
        }
    }
}
