using System;
using System.IO;

namespace Code.Fileee
{
    internal class MyFileStream
    {
        public static void Run()
        {
            // StreamWriter : Ghi dữ liệu dạng văn bản vào file
            FileStream fs = new FileStream("data1.txt", FileMode.Create, FileAccess.ReadWrite);
            StreamWriter s = new StreamWriter(fs);
            s.WriteLine("Hello Fileee");
            s.Flush();
            fs.Close();

            // StreamReader : Đọc dữ liệu dạng văn bản từ file
            fs = new FileStream("data1.txt", FileMode.Open, FileAccess.Read);
            StreamReader r = new StreamReader(fs);
            string line = r.ReadLine();
            Console.WriteLine(line);
            fs.Close();

            // BinaryWriter / BinaryReader : Ghi / Đọc dữ liệu dạng nhị phân
            FileStream fsb = new FileStream("data2.txt", FileMode.Create, FileAccess.ReadWrite);
            BinaryWriter bw = new BinaryWriter(fsb);
            bw.Write(123);
            fsb.Close();

            fsb = new FileStream("data2.txt", FileMode.Open, FileAccess.Read);
            BinaryReader br = new BinaryReader(fsb);
            var i = br.ReadInt32();
            Console.WriteLine(i);
            fsb.Close();

            // using
            using (FileStream fss = new FileStream("data1.txt", FileMode.Create, FileAccess.ReadWrite))
            {
                StreamWriter ss = new StreamWriter(fss);
                ss.WriteLine("Hello There");
                ss.Flush();
            }
        }
    }
}