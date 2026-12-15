using System.Text;

namespace _03_03_HomeWork {
	internal class Program {
		// Завдання 1: вставити рядок у позицію
		static void Task1() {
			Console.Write("Введіть рядок: ");
			string line = Console.ReadLine()!;
			Console.Write("Введіть позицію: ");
			int pos = int.Parse(Console.ReadLine()!);
			Console.Write("Введіть рядок для вставки: ");
			string insert = Console.ReadLine()!;

			if (pos >= 0 && pos <= line.Length)
				Console.WriteLine($"Результат: {line.Insert(pos, insert)}");
			else
				Console.WriteLine("Невірна позиція!");
		}

		// Завдання 2: паліндром
		static void Task2() {
			Console.Write("Введіть слово або фразу: ");
			string text = Console.ReadLine()!;
			string clean = text.Replace(" ", "").ToLower();
			string reversed = "";

			for (int i = clean.Length - 1; i >= 0; i--)
				reversed += clean[i];

			Console.WriteLine(clean == reversed ? $"'{text}' — паліндром!" : $"'{text}' — не паліндром.");
		}

		// Завдання 3: відсоток великих/малих літер
		static void Task3() {
			Console.Write("Введіть текст: ");
			string text = Console.ReadLine()!;
			int upper = 0, lower = 0;

			foreach (char c in text) {
				if (char.IsUpper(c)) upper++;
				if (char.IsLower(c)) lower++;
			}

			double total = text.Length;
			Console.WriteLine($"Великих: {upper} ({Math.Round(upper * 100.0 / total, 2)}%)");
			Console.WriteLine($"Малих: {lower} ({Math.Round(lower * 100.0 / total, 2)}%)");
		}

		// Завдання 4: замінити останні 3 символи слів обраної довжини на "$$$"
		static void Task4() {
			string[] words = { "apple", "banana", "kiwi", "orange", "cat" };
			Console.Write("Введіть довжину слів: ");
			int length = int.Parse(Console.ReadLine()!);

			for (int i = 0; i < words.Length; i++) {
				if (words[i].Length == length)
					words[i] = words[i].Remove(words[i].Length - 3) + "$$$";
			}

			foreach (string word in words)
				Console.Write(word + " ");
			Console.WriteLine();
		}

		// Завдання 5: слово під номером, перша буква
		static void Task5() {
			string text = "Lorem Ipsum is simply dummy text of the printing";
			Console.Write("Введіть номер слова: ");
			int num = int.Parse(Console.ReadLine()!);

			string[] words = text.Split(" ", StringSplitOptions.RemoveEmptyEntries);

			if (num >= 1 && num <= words.Length) {
				string word = words[num - 1];
				Console.WriteLine($"Слово №{num}: '{word}', перша буква: '{word[0]}'");
			}
			else {
				Console.WriteLine("Слова з таким номером немає!");
			}
		}

		// Завдання 6: пробіли → одинарні "*"
		static void Task6() {
			string line = "   hello   world  from   csharp   ";
			string[] words = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
			Console.WriteLine($"Було:  '{line}'");
			Console.WriteLine($"Стало: '{string.Join("*", words)}'");
		}

		// Завдання 7: слова через ", " поки не введуть слово з крапкою (StringBuilder)
		static void Task7() {
			StringBuilder sb = new StringBuilder();
			string word;

			do {
				Console.Write("Введіть слово: ");
				word = Console.ReadLine()!;
				if (!word.EndsWith(".")) {
					if (sb.Length > 0) sb.Append(", ");
					sb.Append(word);
				}
			} while (!word.EndsWith("."));

			Console.WriteLine($"Результат: {sb}");
		}

		static void Main(string[] args) {
			Console.OutputEncoding = Encoding.UTF8;

			Console.Write("Enter task number (1-7): ");
			int choice = int.Parse(Console.ReadLine()!);

			switch (choice) {
				case 1: Task1(); break;
				case 2: Task2(); break;
				case 3: Task3(); break;
				case 4: Task4(); break;
				case 5: Task5(); break;
				case 6: Task6(); break;
				case 7: Task7(); break;
				default: Console.WriteLine("Some error, please try again."); break;
			}

			Console.WriteLine("Bye bye!");
		}
	}
}