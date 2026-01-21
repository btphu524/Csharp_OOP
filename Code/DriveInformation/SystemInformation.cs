using System;
using System.IO;

namespace Code.DriveInformation
{
	internal class SystemInformation
	{
		public static void Run()
		{
			Console.WriteLine("=== THONG TIN HE THONG ===\n");

			// Tên máy tính
			Console.WriteLine("Ten may tinh: " + Environment.MachineName);

			// Tên user đang đăng nhập
			Console.WriteLine("Nguoi dung: " + Environment.UserName);

			// Hệ điều hành
			Console.WriteLine("He dieu hanh: " + Environment.OSVersion);

			// Phiên bản .NET
			Console.WriteLine(".NET Version: " + Environment.Version);

			// Số CPU
			Console.WriteLine("So CPU: " + Environment.ProcessorCount);

			// Bộ nhớ (RAM)
			long memory = GC.GetTotalMemory(false);
			Console.WriteLine("Bo nho dang su dung: {0:N0} bytes", memory);

			// Thông tin ổ đĩa
			Console.WriteLine("\n=== THONG TIN O DIA ===");
			DriveInfo[] drives = DriveInfo.GetDrives();

			foreach (DriveInfo drive in drives)
			{
				if (drive.IsReady)
				{
					Console.WriteLine("\nO dia: " + drive.Name);
					Console.WriteLine("  Loai: " + drive.DriveType);
					Console.WriteLine("  Tong dung luong: {0:N0} bytes", drive.TotalSize);
					Console.WriteLine("  Con trong: {0:N0} bytes", drive.AvailableFreeSpace);
				}
			}
		}
	}
}
