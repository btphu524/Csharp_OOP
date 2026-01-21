using System;
using System.IO;

namespace Code.Fileee
{
    internal class ReadFile
    {
        public static void Run(string name)
        {
            string filePath;

            if (name != "")
            {
                filePath = name;
            }
            else
            {
                Console.Write("Nhap tap tin: ");
                filePath = Console.ReadLine();
            }

            try
            {
                if (!File.Exists(filePath))
                {
                    Console.WriteLine("Tap tin khong ton tai!");
                    return;
                }

                Console.WriteLine("\n=== NOI DUNG TAP TIN ===\n");

                using (StreamReader reader = new StreamReader(filePath))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        Console.WriteLine(line);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Co loi xay ra: " + ex.Message);
            }
        }
    }
}
