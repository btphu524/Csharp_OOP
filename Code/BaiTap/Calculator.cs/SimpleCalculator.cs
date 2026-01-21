using System;

namespace Code.BaiTap.Calculator
{
	internal class SimpleCalculator
	{
		public static void Run()
		{
			Console.WriteLine("=== MAY TINH CA NHAN ===");
			Console.WriteLine("1. Cong");
			Console.WriteLine("2. Tru");
			Console.WriteLine("3. Nhan");
			Console.WriteLine("4. Chia");
			Console.WriteLine("0. Thoat");
			Console.Write("\nChon phep toan: ");

			int choice = int.Parse(Console.ReadLine());

			if (choice == 0)
			{
				Console.WriteLine("Thoat chuong trinh!");
				return;
			}

			Console.Write("Nhap so thu nhat: ");
			double a = double.Parse(Console.ReadLine());

			Console.Write("Nhap so thu hai: ");
			double b = double.Parse(Console.ReadLine());

			double result = 0;

			switch (choice)
			{
				case 1:
					result = a + b;
					break;
				case 2:
					result = a - b;
					break;
				case 3:
					result = a * b;
					break;
				case 4:
					if (b == 0)
					{
						Console.WriteLine("Khong the chia cho 0!");
						return;
					}
					result = a / b;
					break;
				default:
					Console.WriteLine("Lua chon khong hop le!");
					return;
			}

			Console.WriteLine("\nKet qua: " + result);
		}
	}
}
