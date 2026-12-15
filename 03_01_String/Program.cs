using System.Globalization;

namespace _03_01_String {
	internal class Program {
		static void Main(string[] args) {
			Console.OutputEncoding = System.Text.Encoding.UTF8;

			/*
			string name;
			name = "Awenir";

			name = "Ira";
			string lname = "Oliunik";

			string fullname = name + " " + lname;
			Console.WriteLine($"Full name: {fullname}");

			char[] letters = { 'H', 'e', 'l', 'l', 'o', '!' };
			string greeting = new string(letters);
			Console.WriteLine($"Greeting: {greeting}");
			*/

			/*
			string[] words = { "one", "two", "three"};
			for (int i = 0; i < words.Length; i++) {
				Console.Write(words[i] + " ");
			}
			Console.WriteLine();
			Console.WriteLine("-=-=-=-=-=-=-");
			foreach (var w in words) {
				Console.Write(w + " ");
			}
			Console.WriteLine();
			Console.WriteLine("-=-=-=-=-=-=-");
			string message = string.Join(" - ", words);
			Console.WriteLine($"Message: {message}");
			// Console.WriteLine("-=-=-=-=-=-=-");
			// Console.WriteLine($"Message: {string.Join(" - ", words)}");

			string[] splitedWords = message.Split(" - ");
			foreach (var item in splitedWords) {
				Console.WriteLine(item);
			}

			string line = "Lorem Ipsum is simply dummy text of the printing " +
				"and typesetting industry. " +
				"Lorem Ipsum has been the industry's standard " +
				"dummy text ever since 1966, when designers at " +
				"Letraset and James Mosley, the librarian at St Bride " +
				"Printing Library in London, took a 1914 Cicero translation " +
				"and scrambled it to make dummy text for Letraset's Body Type sheets.";

			string [] SplitLine = line.Split(new char[] {' ', '\n', '.', ',', '!', '?'},
				StringSplitOptions.RemoveEmptyEntries);
			Console.WriteLine($"Size arr: {SplitLine.Length}");
			// foreach (var w in SplitLine) {
			// 	Console.WriteLine($"|{w}|");
			// }
			DateTime dt = DateTime.Now;
			Console.WriteLine(dt);
			Console.WriteLine(dt.ToShortDateString());
			Console.WriteLine(dt.ToShortTimeString());
			Console.WriteLine(dt.ToLongTimeString());
			Console.WriteLine(dt.ToLongDateString());
			Console.WriteLine(dt.ToString("hh:mm:ss"));
			Console.WriteLine(dt.ToString("dd.MM.yyyy"));

			DateTime vacation = new DateTime(2026, 12, 18, 18, 00, 00);

			TimeSpan dif = vacation - dt;
			Console.WriteLine(dif);
			Console.WriteLine($"Miliseconds: {dif.Milliseconds}");
			Console.WriteLine($"Seconds: {dif.Seconds}");
			Console.WriteLine($"Minutes: {dif.Minutes}");
			Console.WriteLine($"Hours: {dif.Hours}");
			Console.WriteLine($"Days: {dif.Days}");

			Console.WriteLine($"TotalMiliseconds: {dif.TotalMilliseconds}");
			Console.WriteLine($"TotalSeconds: {dif.TotalSeconds}");
			Console.WriteLine($"TotalMinutes: {dif.TotalMinutes}");
			Console.WriteLine($"TotalHours: {dif.TotalHours}");
			Console.WriteLine($"TotalDays: {dif.TotalDays}");

			dt = dt.AddDays(17);
			dt = dt.AddHours(7);
			dt = dt.AddMinutes(54);
			Console.WriteLine("-=-=-=-");
			Console.WriteLine(dt);
			*/

			/*
			decimal money = 35.084268m;
			CultureInfo culture = new CultureInfo("zh-CN");
			Console.WriteLine(money);
			Console.WriteLine(Math.Round(money, 2));

			Console.WriteLine($"Price of product: {money.ToString("C2", culture)}");

			string nullstr = null;

			if (nullstr != null) {
				nullstr.ToLower();
			}

			// null-conditional-operator

			nullstr?.ToLower();

			string emptyStr = "";

			if(string.IsNullOrEmpty(emptyStr) && string.IsNullOrEmpty(nullstr))
				Console.WriteLine("Is null or empty");

			string str = "            ";
			if (string.IsNullOrWhiteSpace(str))
				Console.WriteLine("Is null or whitespaces!");

			string str1 = "This is text";
			string str2 = "This is test";

			if (string.Compare(str1, str2) == 0)
				Console.WriteLine("str is same");
			else
				Console.WriteLine("In not same");

			string str3 = "This is testing";
			if (str3.Contains("test"))
				Console.WriteLine("Is test in line");
			else
				Console.WriteLine("no test in line");

			string str4 = "Every morning I am brush my teeth";
			string substring = str4.Substring(6, 7);
			Console.WriteLine(substring);
			*/

			/*
			int number = 23;
			string result = String.Format("Number: {0:d5}", number);
			Console.WriteLine(result);
			Console.WriteLine($"Number: {number:d5}");

			double number2 = 25.44;
			Console.WriteLine($"Number2: {number2}");
			Console.WriteLine($"Number2: {number2:f3}");

			long phone = 380123456789;

			string p1 = String.Format("{0:+# (###) ###-##-##}", phone);
			Console.WriteLine(p1);
			*/


			Console.WriteLine($"| Name: {"Ivan",-20}| Age: {23,-6}");
			Console.WriteLine($"| Name: {"Veronika",-20}| Age: {18,-6}");

			string s1 = "hello";
			string s2 = "world";
			string s3 = s1 + " " + s2;
			string s4 = String.Concat(s3, "!!!");
			Console.WriteLine(s4);

			string line1 = "Hello world";
			Console.WriteLine(line1.IndexOf('o'));
			Console.WriteLine(line1.IndexOf("wor"));
			Console.WriteLine(line1.IndexOf("F"));

			string str6 = "  ?   Me tendo to be honest!!!      ";
			str6 = str6.Trim(new char[] {' ', '?', '!'});
			Console.WriteLine($"Line after triming : |{str6}|");

		}
	}
}
