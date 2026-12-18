namespace _05_01_StructRefOut {
	class Point {
		public int X { get; set; }
		public int Y { get; set; }
		public int Z { get; set; }
	}
	internal class Program {

		static void methodWithParams(string name, int count, params int[] marks) {
			Console.WriteLine($"Name: {name}");
			Console.WriteLine($"Count marks: {count}");
			Console.Write("Marks: ");
			foreach (int mark in marks) {
				Console.Write(mark + " ");
			}
			Console.WriteLine();
			Console.WriteLine();
		}

		static void Modify(ref int num, ref string str, ref Point p) {
			num += 1;
			str += "!!!";
			p.X++;
			p.Y++;
		}
		static void getCurrentTime(out int h, out int m, out int s) {
			h = DateTime.Now.Hour;
			m = DateTime.Now.Minute;
			s = DateTime.Now.Second;
		}
		static void TimeLeftToEndLeson() {
			Console.WriteLine($"Now  : {DateTime.Now.ToString("hh:mm:ss")}");
			Console.WriteLine("To   : 18:00:00");
			Console.WriteLine($"Left : {17 - DateTime.Now.Hour}:{59- DateTime.Now.Minute}:{59-DateTime.Now.Second}");
			Console.WriteLine();
		}
		static void Main(string[] args) {
			Console.WriteLine("Hello, World!");
			TimeLeftToEndLeson();
			int h, m, s;
			// Console.WriteLine($"{h}:{m}:{s}");
			getCurrentTime(out h, out m, out s);
			Console.WriteLine($"{h}:{m}:{s}");
			
			
			
			
			
			int num = 10;
			string name = "Helo academy";
			Point point = new Point() { X = 10, Y = 11 };

			Console.WriteLine($"Number: {num}");
			Console.WriteLine($"Str: {name}");
			Console.WriteLine($"Point: {point.X} {point.Y}");

			Modify(ref num, ref name, ref point);

			Console.WriteLine($"Number: {num}");
			Console.WriteLine($"Str: {name}");
			Console.WriteLine($"Point: {point.X} {point.Y}");
			
			/*
			int[] marks = [1, 2, 3, 4, 5, 6, 7, 8, 9];
			methodWithParams("Oleg", 5, marks);
			
			methodWithParams("Vova", 6, [11, 5, 12, 6, 8, 11, 4, 7, 9, 2, 10]);

			methodWithParams("Ira", 11,5,12,6,8,11,4,7,9,2,10);
			methodWithParams("Petro", 12,4,5,7,5,6,7,9,1,8,12);
			methodWithParams("Yosup", 8, 8, 8);
			*/













		}
	}
}
