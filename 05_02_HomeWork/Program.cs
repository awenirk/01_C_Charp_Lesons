namespace _05_02_HomeWork {
	class Calculator {
		public int Add(int a, int b) => a + b;
		public int Sub(int a, int b) => a - b;
		public int Mul(int a, int b) => a * b;
		public int Div(int a, int b) {
			if (b == 0)
				throw new DivideByZeroException("Ділення на нуль неможливе!");
			return a / b;
		}
	}
	class Worker {
		private string name;
		private int age;
		private int salary;
		private DateTime date;
		// Перевірка формату в блоці set{} (як рекомендовано в завданні)
		public string Name {
			get => name;
			set {
				if (string.IsNullOrWhiteSpace(value))
					throw new ArgumentException("Прізвище не може бути порожнім!");
				name = value;
			}
		}
		public int Age {
			get => age;
			set {
				if (value <= 0 || value > 100)
					throw new ArgumentOutOfRangeException(nameof(Age), "Некоректний вік!");
				age = value;
			}
		}
		public int Salary {
			get => salary;
			set {
				if (value <= 0)
					throw new ArgumentOutOfRangeException(nameof(Salary), "Некоректна зарплата!");
				salary = value;
			}
		}
		public DateTime Date {
			get => date;
			set {
				if (value > DateTime.Now)
					throw new ArgumentException("Дата прийняття не може бути майбутньою!");
				date = value;
			}
		}
	}
	internal class Program {
		/*
		Завдання 1:
		Описати клас з ім'ям Worker, що містить наступні поля:
		•	прізвище та ініціали працівника;
		•	вік працівника;
		•	ЗП працівника;
		•	дата прийняття на роботу.
		*/
		/*
		Написати програму, що виконує наступні дії:
		1.	введення з клавіатури даних в масив,
		    що складається з п'яти елементів типу Worker
		    (записи повинні бути впорядковані за алфавітом);
		2.	якщо значення якогось параметру введено
		    не в відповідному форматі - згенерувати відповідний exception.
		3.	вивід на екран прізвища працівника,
		    стаж роботи якого перевищує введене з клавіатури значення.
		*/
		/*
		Рекомендація: перевірку формата даних та генерацію
		    винятку виконуйте в блоці set{} для кожної властивості класа Worker. 
		Завдання 2:
		Створіть клас Calculator.
		У класі реалізувати чотири методи для арифметичних дій:
		1.	Add – додавання
		2.	Sub – віднімання
		3.	Mul – множення
		4.	Div - ділення.
		Метод ділення повинен робити перевірку ділення на нуль,
		    якщо перевірка не проходить, згенерувати виключення.
		*/
		static Worker EnterWorker() {
			Worker temp = new Worker();
			Console.Write("Прізвище та ініціали: ");
			temp.Name = Console.ReadLine()!;          // set{} кине виняток, якщо порожньо
			Console.Write("Вік: ");
			int age;
			if (!int.TryParse(Console.ReadLine(), out age))
				throw new FormatException("Вік введено не числом!");
			temp.Age = age;
			Console.Write("Зарплата: ");
			int salary;
			if (!int.TryParse(Console.ReadLine(), out salary))
				throw new FormatException("Зарплату введено не числом!");
			temp.Salary = salary;
			Console.Write("Дата прийняття на роботу (дд.мм.рррр): ");
			DateTime date;
			if (!DateTime.TryParse(Console.ReadLine(), out date))
				throw new FormatException("Невірний формат дати!");
			temp.Date = date;
			return temp;
		}
		static void Main(string[] args) {
			// ===== Завдання 1: Worker =====
			Worker[] workers = new Worker[5];
			for (int i = 0; i < workers.Length; i++) {
				bool ok = false;
				while (!ok) {
					try {
						workers[i] = EnterWorker();
						ok = true;
					}
					catch (Exception ex) {
						Console.WriteLine($"Помилка: {ex.Message}. Спробуйте ще раз.\n");
					}
				}
			}
			// запис упорядковані за алфавітом (за прізвищем)
			Array.Sort(workers, (a, b) => string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase));
			Console.Write("Введіть стаж (років), який треба перевершити: ");
			int limit;
			if (!int.TryParse(Console.ReadLine(), out limit))
				throw new FormatException("Стаж введено не числом!");
			Console.WriteLine("\nПрацівники зі стабільшим за введене значення:");
			foreach (Worker w in workers) {
				int experience = (int)((DateTime.Now - w.Date).TotalDays / 365);
				if (experience > limit)
					Console.WriteLine($"  {w.Name} — стаж {experience} р., ЗП {w.Salary} грн");
			}
			// ===== Завдання 2: Calculator =====
			Console.Write("\nВведіть два числа (a b): ");
			string[] parts = Console.ReadLine()!.Split(' ');
			int a = int.Parse(parts[0]);
			int b = int.Parse(parts[1]);
			Calculator calc = new Calculator();
			Console.WriteLine($"Add: {calc.Add(a, b)}");
			Console.WriteLine($"Sub: {calc.Sub(a, b)}");
			Console.WriteLine($"Mul: {calc.Mul(a, b)}");
			try {
				Console.WriteLine($"Div: {calc.Div(a, b)}");
			}
			catch (DivideByZeroException ex) {
				Console.WriteLine($"Div: помилка — {ex.Message}");
			}
		}
	}
}