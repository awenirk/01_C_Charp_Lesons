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

		static void Modify(int num, string str, Point p) {
			num += 1;
			str += "!!!";
			p.X++;
			p.Y++;
		}

		static void Main(string[] args) {
			Console.WriteLine("Hello, World!");

			int num = 10;
			string name = "Helo academy";
			Point point = new Point() { X = 10, Y = 11 };

			Console.WriteLine($"Number: {num}");
			Console.WriteLine($"Str: {name}");
			Console.WriteLine($"Point: {point.X} {point.Y}");

			Modify(num, name, point);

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
