using System;
using System.IO;

namespace Code.Folder
{
	internal class MyFolder
	{
		public static void Run()
		{
			// Lấy thông tin về thư mục hiện tại
			DirectoryInfo currDir = new DirectoryInfo(".");
			Console.WriteLine("Current Directory: " + currDir.FullName);

			DirectoryInfo duongdan = new DirectoryInfo(@"E:\Documents\InternDev\C#");
			Console.WriteLine("Directory Full Name: " + duongdan.FullName);
			Console.WriteLine("Directory Name: " + duongdan.Name);
			Console.WriteLine("Parent Directory: " + duongdan.Parent);
			Console.WriteLine("Attributes: " + duongdan.Attributes);
			Console.WriteLine("Creation Time: " + duongdan.CreationTime);

			// Tạo một thư mục mới
			//string newDirPath = @"E:\Documents\InternDev\C#\NewFolder";
			//if (!Directory.Exists(newDirPath))
			//{
			//	Directory.CreateDirectory(newDirPath);
			//	Console.WriteLine("Created Directory: " + newDirPath);
			//}
			//else
			//{
			//	Console.WriteLine("Directory already exists: " + newDirPath);
			//}

			// Xóa thư mục
			//if (Directory.Exists(newDirPath))
			//{
			//	Directory.Delete(newDirPath);
			//	Console.WriteLine("Deleted Directory: " + newDirPath);
			//}

			// Trả về danh sách file nằm trong path
			string path = @"E:\Documents\InternDev\C#";
			string[] files = Directory.GetFiles(path);
			Console.WriteLine("Files in Directory: " + path);
			foreach (string file in files)
			{
				Console.WriteLine(file);
			}

			// Tìm kiếm file
			// Tìm kiếm tất cả các file .txt trong thư mục và các thư mục con
			// TopDirectoryOnly: chỉ tìm thư mục chỉ định
			// AllDirectories: tìm kiếm trong thư mục chỉ định và tất cả các thư mục con
			FileInfo[] txtFiles = duongdan.GetFiles("*.txt", SearchOption.AllDirectories);
			Console.WriteLine("Tìm thấy: {0} file", txtFiles.Length);
			foreach (FileInfo txtFile in txtFiles)
			{
				Console.WriteLine(txtFile.FullName);
			}
		}
	}
}