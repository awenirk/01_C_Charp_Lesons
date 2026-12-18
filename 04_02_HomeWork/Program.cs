namespace _04_02_HomeWork {
	internal class Program {
		/* Завдання 1:
		    Розробити клас «Freezer», який описує морозильну камеру з дотриманням наступних вимог:
		1. Реалізувати не менше п'яти закритих полів (різних типів),
		    що представляють основні характеристики класу.
		2. Створити не менше двох статичних полів (різних типів), що представляють
		    спільні характеристики об'єктів даного класу.
		3. Створити статичний конструктор для ініціалізації статичних полів.
		
		4. Обов'язковою вимогою є реалізація декількох перевантажених конструкторів,
		    аргументи яких визначаються студентом,
		    виходячи із специфіки реалізованого класу і
		    так само реалізація конструктора за замовчуванням.
		    По можливості застосувати делегування конструкторів.
		5. Перевизначити алгоритм методу ToString(),
		    який буде повертати інформацію про об’єкт у вигляді рядка.	
		6. Перенести описи всіх методів в інший файл, використовуючи partial class.
		7. Створити масив (не менше 5 елементів) об'єктів створеного класу та показати інформацію по кожному.
		*/
			static void Main(string[] args) {
				Freezer[] freezers = new Freezer[] {
				new Freezer(),
                new Freezer(200),
                new Freezer(300, -20),
                new Freezer(150, -15, 1200, true),
                new Freezer(400, -24, 1800, true, DateTime.Now.AddYears(-1))
            };
				Console.WriteLine($"Виробник (спільний): {Freezer.Company}, макс. температура: {Freezer.MaxTemperature} °C");
				Console.WriteLine();
				foreach (Freezer f in freezers) {
					Console.WriteLine(f.ToString());
					Console.WriteLine();
				}
			}
		}
		partial class Freezer {
			private int volume;
			private double price;
			private bool hasDoors;
			private DateTime purchaseDate;
			private int minTemp;
			private static string company;
			private static int maxTemperature;
			static Freezer() {
				company = "Samsung";
				maxTemperature = 15;
			}
			public Freezer() : this(0, -18, 0, false, DateTime.Now) { }
			public Freezer(int volume) : this(volume, -18, 0, false, DateTime.Now) { }
			public Freezer(int volume, int minTemp) : this(volume, minTemp, 0, false, DateTime.Now) { }
			public Freezer(int volume, int minTemp, double price, bool hasDoors)
				: this(volume, minTemp, price, hasDoors, DateTime.Now) { }
			public Freezer(int volume, int minTemp, double price, bool hasDoors, DateTime purchaseDate) {
				this.volume = volume;
				this.minTemp = minTemp;
				this.price = price;
				this.hasDoors = hasDoors;
				this.purchaseDate = purchaseDate;
			}
			public override string ToString() {
				return $"Морозильна камера [{company}]: об'єм {volume} л, " +
					   $"т° від {minTemp} до {maxTemperature} °C, " +
					   $"ціна {price} грн, " +
					   $"двері: {(hasDoors ? "є" : "нема")}, " +
					   $"куплена {purchaseDate:dd.MM.yyyy}";
			}
		}
	}