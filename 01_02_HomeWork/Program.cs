using System.Runtime.ExceptionServices;
using System.Text;

namespace _01_02_HomeWork {
	internal class Program {
		/*
		Завдання 1 Виведіть на екран цитату Б'ярна Страуструпа:
		It's easy to win forgiveness for being wrong;
		being right is what gets you into real trouble.

		Приклад виводу:
		It's easy to win forgiveness for being wrong;
		being right is what gets you into real trouble.
		Bjarne Stroustrup
		*/
		static void Task1() {
			Console.WriteLine("It's easy to win forgiveness for being wrong;");
			Console.WriteLine("being right is what gets you into real trouble.");
			Console.WriteLine("Bjarne Stroustrup");
		}
		/*
		Завдання 2 Користувач вводить з клавіатури п'ять чисел.
		Необхідно знайти суму чисел, максимум і мінімум з п'яти чисел,
		добуток чисел. Результат обчислень вивести на екран.
		*/
		static void Task2() {
			int n1, n2, n3, n4, n5;
			Console.Write("| Enter 1 num: ");
			n1 = int.Parse(Console.ReadLine());
			Console.Write("| Enter 2 num: ");
			n2 = int.Parse(Console.ReadLine());
			Console.Write("| Enter 3 num: ");
			n3 = int.Parse(Console.ReadLine());
			Console.Write("| Enter 4 num: ");
			n4 = int.Parse(Console.ReadLine());
			Console.Write("| Enter 5 num: ");
			n5 = int.Parse(Console.ReadLine());
			Console.WriteLine($"| Сума чисел: {n1+n2+n3+n4+n5}");
		}
		/*
		Завдання 3 Користувач з клавіатури вводить шестизначне число.
		Необхідно перевернути число і відобразити результат.
		Наприклад, якщо введено 341256, результат 652143.
		*/
		static void Task3() {
			int num;
			do {
				Console.Write("Введіть шестизначне число: ");
				num = int.Parse(Console.ReadLine());
				if (num < 999999 && num > 100000) {
					Console.WriteLine("Число введено коректно!");
				}
				else if (num > 999999) {
					Console.WriteLine("Число більше ніж потрібно");
					Console.WriteLine("Спробуй знову!");
				}
				else if (num < 100000) {
					Console.WriteLine("Число меньший ніж потрібно");
					Console.WriteLine("Спробуй знову!");
				}
			} while (num > 999999 || num < 100000);
			string text = num.ToString();
			string newText = "";
			for (int i = text.Length; i > 0; i--) {
				newText += text[i-1];
			}
			Console.WriteLine($"Перевернуте число: {newText}");
		}
		/*
		Завдання 4
		Користувач вводить з клавіатури межі числового діапазону.
		Потрібно показати усі числа Фібоначчі з цього діапазону.
		Числа Фібоначчі — елементи числової послідовності,
		у якій перші два числа дорівнюють 0 і 1, а кожне наступне
		число дорівнює сумі двох попередніх чисел. Наприклад,
		якщо вказано діапазон 0–20, результат буде: 0, 1, 1, 2, 3, 5, 8, 13.
		*/
		static void Task4() {
			Console.Write("Введіть початок діапазону: ");
			int start = int.Parse(Console.ReadLine());

			Console.Write("Введіть кінець діапазону: ");
			int end = int.Parse(Console.ReadLine());

			Console.Write("Числа Фібоначчі у діапазоні {0}–{1}: ", start, end);

			int a = 0, b = 1;

			while (a <= end) {
				if (a >= start) Console.Write($"{a} ");

				int next = a + b;
				a = b;
				b = next;
			}
			Console.WriteLine();
		}
 		/*
		Завдання 5
		Дано цілі додатні числа A і B (A < B).
		Вивести усі цілі числа від A до B включно;
		кожне число має виводитися у новому рядку;
		при цьому кожне число має виводитися у кількість разів, рівну його значенню.
		Наприклад: якщо А = 3, а В = 7,
		то програма має сформувати в консолі такий висновок:
		3 3 3
		4 4 4 4
		5 5 5 5 5
		6 6 6 6 6 6
		7 7 7 7 7 7 7
		*/
		static void Task5() {
			int A, B;
			do {
				Console.Write("Введіть початок діапазону: ");
				A = int.Parse(Console.ReadLine());
				Console.Write("Введіть кінець діапазону: ");
				B = int.Parse(Console.ReadLine());
				if (A > B) Console.WriteLine("A має бути меньша за B!");
				else if (A == B) Console.WriteLine("Числа рівні!");
			} while (A > B);
			for (int i = A; i <= B; i++) {
				for (int j = 1; j <= i; j++) {
					Console.Write(i + " ");
				}
				Console.WriteLine();
			}
		}
		/*
		Завдання 6
		Користувач з клавіатури вводить довжину лінії,
		символ заповнювач, напрямок лінії (горизонтальна, вертикальна).
		Програма відображає лінію по заданих параметрах. Наприклад: +++++.
		Параметри лінії: горизонтальна лінія, довжина дорівнює п'яти, символ заповнювач +.
		*/
		static void Task6() {
			Console.Write("Введіть довжину лінії: ");
			int a = int.Parse(Console.ReadLine());
			Console.Write("Введіть символ: ");
			string b = Console.ReadLine();
			Console.Write("Введіть нахил (1. Горизонтальна, 2. Вертикальна): ");
			int c = int.Parse(Console.ReadLine());
			switch (c) {
				case 1:
					for (int i = 0; i < a; i++) {
						Console.Write(b + " ");
					}
					break;
				case 2:
					for (int i = 0; i < a; i++) {
						Console.WriteLine(b);
					}
					break;
				default: break;
			}
		}
		static void Main(string[] args) {
			Console.OutputEncoding = Encoding.UTF8;
			Console.WriteLine("Hello, World!");
			// Task1();
			// Task2();
			// Task3();
			// Task4();
			// Task5();
			Task6();
		}
	}
}
