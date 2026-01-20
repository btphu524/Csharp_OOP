using System;
using System.IO;

namespace Code.Fileee
{
	internal class CopyFileExample
	{
		public static void Run()
		{
            string origfile = @"E:\Documents\InternDev\C#\Code\Code\Fileee\input.txt";

            string folder = Path.GetDirectoryName(origfile);
            string newfile = Path.Combine(folder, "input_copy.txt");


            try
            {
                File.Copy(origfile, newfile);
                Console.WriteLine("Copy thanh cong!");
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("File nguon khong ton tai!");
            }
            catch (IOException)
            {
                Console.WriteLine("File dich da ton tai!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Co loi xay ra: " + ex.Message);
            }
            Console.WriteLine("...Done");
		}
	}
}