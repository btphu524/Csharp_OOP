using System;
using System.IO;

namespace Code.Fileee
{
    internal class FileInformation
    {
        public static void Run()
        {
            Console.Write("Nhap ten tap tin (duong dan): ");
            string filePath = Console.ReadLine();

            try
            {
                FileInfo file = new FileInfo(filePath);

                if (!file.Exists)
                {
                    Console.WriteLine("Tap tin khong ton tai!");
                    return;
                }

                Console.WriteLine("\n=== THONG TIN TAP TIN ===");
                Console.WriteLine("Ten file: " + file.Name);
                Console.WriteLine("Duong dan day du: " + file.FullName);
                Console.WriteLine("Thuoc tinh: " + file.Attributes);
                Console.WriteLine("Ngay tao: " + file.CreationTime);
                Console.WriteLine("Lan truy cap cuoi: " + file.LastAccessTime);
                Console.WriteLine("Lan chinh sua cuoi: " + file.LastWriteTime);
                Console.WriteLine("Kich thuoc: {0:N0} bytes", file.Length);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Co loi xay ra: " + ex.Message);
            }
        }
    }
}
