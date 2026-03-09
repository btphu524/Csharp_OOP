using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test
{
    internal class QuanLySinhVien
    {
        List<SinhVien> dsSinhVien = new List<SinhVien>();

        // Nhập thông tin sinh viên
        public SinhVien NhapThongTin()
        {
            string ten, gioiTinh;
            int tuoi;
            float toan, ly, hoa;
            Console.WriteLine("=== Nhập thông tin sinh viên ===");

            do
            {
                Console.Write("Nhập tên: ");
                ten = Console.ReadLine() ?? "";

            } while (string.IsNullOrWhiteSpace(ten));

            do
            {
                Console.Write("Nhập giới tính (Nam/Nữ): ");
                gioiTinh = Console.ReadLine() ?? "";

            } while (string.IsNullOrWhiteSpace(gioiTinh) || (gioiTinh != "Nam" && gioiTinh != "Nu"));

            Console.Write("Nhập tuổi: ");
            while (!int.TryParse(Console.ReadLine(), out tuoi) || tuoi <= 0)
            {
                Console.Write("Tuổi không hợp lệ, vui lòng nhập lại: ");
            }

            Console.Write("Nhập điểm toán (0-10): ");
            while (!float.TryParse(Console.ReadLine(), out toan) || toan < 0 || toan > 10)
            {
                Console.Write("Điểm phải từ 0-10, vui lòng nhập lại: ");
            }

            Console.Write("Nhập điểm lý (0-10): ");
            while (!float.TryParse(Console.ReadLine(), out ly) || ly < 0 || ly > 10)
            {
                Console.Write("Điểm phải từ 0-10, vui lòng nhập lại: ");
            }

            Console.Write("Nhập điểm hóa (0-10): ");
            while (!float.TryParse(Console.ReadLine(), out hoa) || hoa < 0 || hoa > 10)
            {
                Console.Write("Điểm phải từ 0-10, vui lòng nhập lại: ");
            }

            SinhVien sv = new SinhVien(ten, gioiTinh, tuoi, toan, ly, hoa);
            return sv;
        }

        // Thêm sinh viên
        public void Them(SinhVien sv)
        {
            dsSinhVien.Add(sv);
            Console.WriteLine("Thêm sinh viên mới thành công!");
        }

        // Tìm sinh viên theo ID
        public SinhVien TimTheoID(int id)
        {
            foreach (SinhVien sv in dsSinhVien)
            {
                if (sv.Id == id)
                    return sv;
            }
            Console.WriteLine($"Không tìm thấy sinh viên có id: {id}");
            return null;
        }

        // Cập nhật thông tin sinh viên bởi ID
        public void CapNhatTheoID(int id)
        {
            SinhVien sv = TimTheoID(id);
            if (sv == null) return;

            string ten, gioiTinh;
            int tuoi;
            float toan, ly, hoa;

            Console.WriteLine("=== Nhập thông tin mới ===");

            do
            {
                Console.Write("Nhập tên: ");
                ten = Console.ReadLine() ?? "";

            } while (string.IsNullOrWhiteSpace(ten));

            do
            {
                Console.Write("Nhập giới tính (Nam/Nữ): ");
                gioiTinh = Console.ReadLine() ?? "";

            } while (string.IsNullOrWhiteSpace(gioiTinh) || (gioiTinh != "Nam" && gioiTinh != "Nu"));

            Console.Write("Nhập tuổi: ");
            while (!int.TryParse(Console.ReadLine(), out tuoi) || tuoi <= 0)
            {
                Console.Write("Tuổi không hợp lệ, vui lòng nhập lại: ");
            }

            Console.Write("Nhập điểm toán (0-10): ");
            while (!float.TryParse(Console.ReadLine(), out toan) || toan < 0 || toan > 10)
            {
                Console.Write("Điểm phải từ 0-10, vui lòng nhập lại: ");
            }

            Console.Write("Nhập điểm lý (0-10): ");
            while (!float.TryParse(Console.ReadLine(), out ly) || ly < 0 || ly > 10)
            {
                Console.Write("Điểm phải từ 0-10, vui lòng nhập lại: ");
            }

            Console.Write("Nhập điểm hóa (0-10): ");
            while (!float.TryParse(Console.ReadLine(), out hoa) || hoa < 0 || hoa > 10)
            {
                Console.Write("Điểm phải từ 0-10, vui lòng nhập lại: ");
            }

            sv.Ten = ten;
            sv.GioiTinh = gioiTinh;
            sv.Tuoi = tuoi;
            sv.DToan = toan;
            sv.DLy = ly;
            sv.DHoa = hoa;
            sv.CapNhatTT();

            Console.WriteLine("Cập nhật thông tin sinh viên thành công!");
        }

        // Xóa sinh viên bởi ID
        public void XoaTheoID(int id)
        {
            SinhVien sv = TimTheoID(id);
            if (sv == null) return;
            dsSinhVien.Remove(sv);

            Console.WriteLine("Xóa sinh viên thành công!");
        }

        // Tìm kiếm sinh viên theo tên
        public List<SinhVien> TimTheoTen(string ten)
        {
            List<SinhVien> ketQua = new List<SinhVien>();

            foreach (SinhVien sv in dsSinhVien)
            {
                if (sv.Ten.ToLower().Contains(ten.ToLower()))
                {
                    ketQua.Add(sv);
                }
            }

            return ketQua;
        }

        // Sắp xếp sinh viên theo điểm trung bình (GPA)
        public void SapXepTheoDTB()
        {
            for (int i = 0; i < dsSinhVien.Count - 1; i++)
            {
                for (int j = i + 1; j < dsSinhVien.Count; j++)
                {
                    if (dsSinhVien[i].DTB < dsSinhVien[j].DTB)
                    {
                        SinhVien temp = dsSinhVien[i];
                        dsSinhVien[i] = dsSinhVien[j];
                        dsSinhVien[j] = temp;
                    }
                }
            }
            Console.WriteLine("Danh sách sinh viên sắp xếp theo điểm trung bình");
            HienThiDanhSach();
        }

        // Sắp xếp sinh viên theo tên
        public void SapXepTheoTen()
        {
            for (int i = 0; i < dsSinhVien.Count - 1; i++)
            {
                for (int j = i + 1; j < dsSinhVien.Count; j++)
                {
                    if (dsSinhVien[i].Ten.CompareTo(dsSinhVien[j].Ten) > 0)
                    {
                        SinhVien temp = dsSinhVien[i];
                        dsSinhVien[i] = dsSinhVien[j];
                        dsSinhVien[j] = temp;
                    }
                }
            }
            Console.WriteLine("Danh sách sinh viên sắp xếp theo tên");
            HienThiDanhSach();
        }

        // Sắp xếp sinh viên theo ID
        public void SapXepTheoID()
        {
            for (int i = 0; i < dsSinhVien.Count - 1; i++)
            {
                for (int j = i + 1; j < dsSinhVien.Count; j++)
                {
                    if (dsSinhVien[i].Id > dsSinhVien[j].Id)
                    {
                        SinhVien temp = dsSinhVien[i];
                        dsSinhVien[i] = dsSinhVien[j];
                        dsSinhVien[j] = temp;
                    }
                }
            }
            Console.WriteLine("Danh sách sinh viên sắp xếp theo ID");
            HienThiDanhSach();
        }

        // Hiển thị danh sách sinh viên
        public void HienThiDanhSach()
        {
            foreach (SinhVien sv in dsSinhVien)
            {
                sv.HienThi();
            }
        }

        public void Menu()
        {
            Console.WriteLine("===========  MENU  ===========");
            Console.WriteLine("1. Thêm sinh viên.");
            Console.WriteLine("2. Cập nhật thông tin sinh viên.");
            Console.WriteLine("3. Xóa sinh viên bởi ID.");
            Console.WriteLine("4. Tìm kiếm sinh viên theo tên.");
            Console.WriteLine("5. Sắp xếp sinh viên theo điểm trung bình (GPA).");
            Console.WriteLine("6. Sắp xếp sinh viên theo tên.");
            Console.WriteLine("7. Sắp xếp sinh viên theo ID.");
            Console.WriteLine("8. Hiển thị danh sách sinh viên.");
            Console.WriteLine("9. Thoát chương trình.");
            Console.WriteLine("===============================");
        }

        public void Start()
        {
            while (true)
            {
                Menu();
                Console.Write("Nhập lựa chọn: ");
                int choice;
                while (!int.TryParse(Console.ReadLine(), out choice) || choice >= 10)
                {
                    Console.Write("Không hợp lệ, vui lòng nhập lại: ");
                }
                switch (choice)
                {
                    case 1:
                        SinhVien sv = NhapThongTin();
                        Them(sv);
                        break;
                    case 2:
                        Console.Write("Nhập ID sinh viên cần cập nhật: ");
                        int id2;
                        while (!int.TryParse(Console.ReadLine(), out id2) || id2 <= 0)
                        {
                            Console.Write("ID không hợp lệ, vui lòng nhập lại: ");
                        }
                        CapNhatTheoID(id2);
                        break;
                    case 3:
                        Console.Write("Nhập ID sinh viên muốn xóa: ");
                        int id3;
                        while (!int.TryParse(Console.ReadLine(), out id3) || id3 <= 0)
                        {
                            Console.Write("ID không hợp lệ, vui lòng nhập lại: ");
                        }
                        XoaTheoID(id3);
                        break;
                    case 4:
                        string ten;
                        Console.Write("Nhập tên sinh viên cần tìm kiếm: ");
                        do
                        {
                            ten = Console.ReadLine() ?? "";

                        } while (string.IsNullOrWhiteSpace(ten));
                        List<SinhVien> lst = TimTheoTen(ten);
                        foreach (SinhVien tmp in lst)
                            tmp.HienThi();
                        break;
                    case 5:
                        SapXepTheoDTB();
                        break;
                    case 6:
                        SapXepTheoTen();
                        break;
                    case 7:
                        SapXepTheoID();
                        break;
                    case 8:
                        HienThiDanhSach();
                        break;
                    case 9:
                        Console.WriteLine("Thoát chương trình...");
                        return;
                }
                Console.WriteLine("Bấm phím bất kì để tiếp tục...");
                Console.ReadKey();
                Console.Clear();
            }
        }
    }
}
