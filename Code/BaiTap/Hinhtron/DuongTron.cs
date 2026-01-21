using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Code.BaiTap.Hinhtron
{
    internal class DuongTron
    {
        public float BanKinh { get; set; }
        public float TamX { get; set; }
        public float TamY { get; set; }

        public DuongTron(float banKinh, float tamX, float tamY)
        {
            BanKinh = banKinh;
            TamX = tamX;
            TamY = tamY;
        }

        public float TinhChuVi()
        {
            return 2 * (float)Math.PI * BanKinh;
        }

        public float TinhDienTich()
        {
            return (float)Math.PI * BanKinh * BanKinh;
        }

        public static void Run()
        {
            Console.Write("Nhap ban kinh duong tron: ");
            float banKinh;
            while (!float.TryParse(Console.ReadLine(), out banKinh) || banKinh <= 0)
            {
                Console.Write("Nhap sai, vui long nhap lai ban kinh duong tron: ");
            }
            Console.Write("Nhap toa do tam duong tron (X Y): ");
            string[] toaDoTam;
            float tamX, tamY;
            while (true)
            {
                toaDoTam = Console.ReadLine().Split(' ');
                if (toaDoTam.Length == 2 &&
                    float.TryParse(toaDoTam[0], out tamX) &&
                    float.TryParse(toaDoTam[1], out tamY))
                {
                    break;
                }
                Console.Write("Nhap sai, vui long nhap lai toa do tam duong tron (X Y): ");
            }
            DuongTron dt = new DuongTron(banKinh, tamX, tamY);
            Console.WriteLine("Thong tin duong tron:");
            Console.WriteLine("Tam duong tron: (" + dt.TamX + ", " + dt.TamY + ")");
            Console.WriteLine("Ban kinh duong tron: " + dt.BanKinh);
            Console.WriteLine("Chu vi duong tron: " + dt.TinhChuVi());
            Console.WriteLine("Dien tich duong tron: " + dt.TinhDienTich());
        }
    }
}
