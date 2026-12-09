using System.Text;

namespace _01_01_Intro
{
	class Program
	{
		static void Main(string[] args)
		{
			/*
			Console.WriteLine("Hello, World!");
			Console.WriteLine("Hello, World!");
			Console.Write("\tHello, World!\n");
			Console.Write("\"Hello, World!\"\n");
			Console.Write("\'Hello, World!\'\n");
			Console.Write("\\Hello, World!\\\n");

			Console.Write("Enter number: ");
			string str = Console.ReadLine();
			float num = float.Parse(str);
			Console.WriteLine(str);
			Console.WriteLine(str + "!!!");
			Console.WriteLine(str + "!!!");
			Console.WriteLine(str + 500);
			Console.WriteLine("You entered number: " + num);
			Console.WriteLine("You entered number: " + num + 500);
			Console.WriteLine($"You entered number: {num + 500}");

			DateTime now = DateTime.Now;
			Console.WriteLine(now);

			
			//for (int i = 0; i < 10; i++) {
			//	System.Console.Clear();
			//	Console.WriteLine(now);
			//	Console.Write("Enter to continue...");
			//	Console.ReadLine();
			//}
			//for (int i = 0; i < 10; i++) {
			//	System.Console.Clear();
			//	now = DateTime.Now;
			//	Console.WriteLine(now);
			//	Console.Write("Enter to continue...");
			//	Console.ReadLine();
			//}

			Console.WriteLine(now.ToShortDateString());	
			Console.WriteLine(now.ToLongDateString());	
			Console.WriteLine(now.ToShortTimeString());	
			Console.WriteLine(now.ToLongTimeString());	
			Console.WriteLine(now.ToString("yyyy-MM-dd"));

			bool myBool = true;
			short myShort = 100;
			int myInt = 7;
			float myFloat = 3.14f;
			double b = 5.77d;
			decimal d = 2.587554m;
			int g = (int)6.5; // explicit

			Console.WriteLine($"{myBool}");
			Console.WriteLine($"{myShort}");
			Console.WriteLine($"{myInt}");
			Console.WriteLine($"{myFloat}");
			Console.WriteLine($"{b}");
			Console.WriteLine($"{d}");
			Console.WriteLine($"{g}");

			Console.BackgroundColor = ConsoleColor.DarkRed;
			Console.ForegroundColor = ConsoleColor.Black;
			Console.OutputEncoding = Encoding.UTF8;
			Console.WriteLine("Українські символи в консолі!!");
			Console.WriteLine("Українські символи в консолі!!");
			Console.ResetColor();
			Console.WriteLine("Українські символи в консолі!!");
			Console.WriteLine("Українські символи в консолі!!");

			int a = 5; //stac
			//Nullable<int>b = null;
			// int? b = null;
			//int c = null
			int? digit = null;
			int? k = null;

			int A = 4;
			// Int32 B = 65;
			int B = 65;
			// ------- 1 ------
			string res = "";
			if (digit == null)
			{
				res = "Empty";
			}
			else
				res = "Full";
			// ------- 2 ------
			res = (digit == null) ? "Empty" : "Full";
			// ------- 3 ------ Null conditional operator
			res = "Full"??"Empty";

			Random random = new Random();
			Console.WriteLine(random.NextDouble());
			Console.WriteLine(Math.Round(random.NextDouble(), 2));
			Console.WriteLine(random.Next(100));
			Console.WriteLine(random.Next(100, 500));
			for (int i = 0; i < 10; i++) {
				Console.WriteLine(random.Next(10, 70));
			}

			if (3 > 8) {
				Console.WriteLine("3 is greater than 8");
			}
			else {
				Console.WriteLine("3 is not greater than 8");
			}

			for (int i = 0; i < 10; i++) {

			}
			while (true) { }

			do {

			} while (true);
			// switch (switch_on) {
			// 	default: break;
			// }

			*/
		}
	}
}
