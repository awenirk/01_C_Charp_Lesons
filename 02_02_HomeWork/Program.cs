using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Threading.Channels;

namespace _02_02_HomeWork {
	internal class Program {
		/* Завдання 1
		Створіть додаток, який відображає кількість парних,
		непарних, унікальних елементів масиву.
		*/
		static void Task1(int[] array) {
			int countParnih = 0, countNeparnih = 0, countUnicalnih = 0;
			int[] newArray = new int[0];
			for (int i = 0; i < array.Length; i++) {
				if (array[i] % 2 == 0) countParnih++;
				if (array[i] % 2 != 0) countNeparnih++;
				for (int j = 0; j < array.Length; j++) {
					if (array[i] != newArray[j]) {
						newArray.Append(array[i]);
						countNeparnih++;
					}
				}
			}
			Console.WriteLine($"Кількість парних: {countParnih}");
			Console.WriteLine($"Кількість не парних: {countNeparnih}");
			Console.WriteLine($"Кількість цнікальних елементиів: {countUnicalnih}");
		}
		
		/* Завдання 2
		Створіть додаток, який відображає кількість значень у
		масиві менше заданого параметра користувачем. Наприклад,
		кількість значень менших, ніж 7 (7 введено користувачем
		з клавіатури).
		*/
		static void Task2(int[] arr) {
			int count = 0;
			Console.WriteLine("Введіть число: ");
			int num = int.Parse(Console.ReadLine()!);
			for (int i = 0; i < arr.Length; i++) {
				if (arr[i] < num) count++;
			}
			Console.WriteLine($"Кількість чисел меньших за {num}: {count}");
		}

		/* Завдання 3
		Оголосити одновимірний (5 елементів) масив з назвою
		A i двовимірний масив (3 рядки, 4 стовпці) дробових чисел
		з назвою B. Заповнити одновимірний масив А числами,
		введеними з клавіатури користувачем, а двовимірний
		масив В — випадковими числами за допомогою циклів.
		Вивести на екран значення масивів: масиву А — в один
		рядок, масиву В — у вигляді матриці.

		Знайти у даних масивах:
			загальний максимальний елемент,
			мінімальний елемент,
			загальну суму усіх елементів,
			загальний добуток усіх елементів,
			суму парних елементів масиву А,
			суму непарних стовпців масиву В.
		*/
		static void Task3() {
			Random random = new Random();
			int[] A = new int[5];
			double[,] B = new double[3, 4];

			#region add, print
			for (int i = 0; i < A.Length; i++) {
				Console.Write($"Введіть число {i+1}: ");
				A[i] = (int.Parse(Console.ReadLine()!));
			}
			Console.WriteLine("-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-");
			PrintArray("Your array A: ", A);
			Console.WriteLine("-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-");
			Console.WriteLine("Your array B:");
			for (int i = 0; i < B.GetLength(0); i++) {
				Console.Write("|");
				for (int j = 0; j < B.GetLength(1); j++) {
					B[i, j] = Math.Round((random.Next(10, 99) + random.NextDouble()), 2);
					Console.Write($"{B[i, j]} |".PadLeft(8));
				}
				Console.WriteLine();
			}
			Console.WriteLine("-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-");
			#endregion

			double max = A[0];
			double min = A[0];
			double sum = 0;
			double mult = 1;
			int evenSum = 0;
			double oddColumnsSum = 0;

			for (int i = 0; i < A.Length; i++) {
				if (A[i] > max) max = A[i];
				if (A[i] < min) min = A[i];
				sum += A[i];
				mult *= A[i];
				if (A[i] % 2 == 0) evenSum += A[i];
			}

			for (int i = 0; i < B.GetLength(0); i++) {
				for (int j = 0; j < B.GetLength(1); j++) {
					if (B[i, j] > max) max = B[i, j];
					if (B[i, j] < min) min = B[i, j];
					sum += B[i, j];
					mult *= B[i, j];
					if (j % 2 != 0) oddColumnsSum += B[i, j];
				}
			}

			Console.WriteLine($"Max element: {max}");
			Console.WriteLine($"Min element: {min}");
			Console.WriteLine($"Sum of all elements: {sum}");
			Console.WriteLine($"Multiplication of all elements: {mult}");
			Console.WriteLine($"Sum of even elements in A: {evenSum}");
			Console.WriteLine($"Sum of odd columns in B: {oddColumnsSum}");
		}

		/* Завдання 4
		Дано двовимірний масив розміром 5×5, заповне-
		ний випадковими числами з діапазону від –100 до 100.
		Визначити суму елементів масиву, розташованих між
		мінімальним і максимальним елементами.
		*/
		static void Task4() {
			Random random = new Random();
			int[,] arr = new int[5, 5];

			#region add, print
			Console.WriteLine("-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-");
			for (int i = 0; i < arr.GetLength(0); i++) {
				Console.Write("|");
				for (int j = 0; j < arr.GetLength(1); j++) {
					arr[i, j] = random.Next(-100, 100);
					Console.Write($"{arr[i, j]} |".PadLeft(6));
				}
				Console.WriteLine();
			}
			Console.WriteLine("-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-");
			#endregion
			int min = arr[0, 0];
			int max = arr[0, 0];
			int minIndex = 0;
			int maxIndex = 0;

			for (int i = 0; i < arr.GetLength(0); i++) {
				for (int j = 0; j < arr.GetLength(1); j++) {

					if (arr[i, j] < min) {
						min = arr[i, j];
						minIndex = i * arr.GetLength(1) + j;
					}

					if (arr[i, j] > max) {
						max = arr[i, j];
						maxIndex = i * arr.GetLength(1) + j;
					}
				}
			}

			int sum = 0;
			int start = Math.Min(minIndex, maxIndex);
			int end = Math.Max(minIndex, maxIndex);

			for (int i = start + 1; i < end; i++) {
				sum += arr[i / arr.GetLength(1), i % arr.GetLength(1)];
			}

			Console.WriteLine($"Min: {min}");
			Console.WriteLine($"Max: {max}");
			Console.WriteLine($"Sum between min and max: {sum}");
		}

		/* Завдання 5:
		Визначити кількість елементів в заданому масиві,
		що відрізняються від мінімального на 5.
		*/
		static void Task5(int[] arr) {
			int max = arr[0];
			int min = arr[0];
			for (int i = 1; i < arr.Length; i++) {
				if (arr[i] > max) max = arr[i];
			}
			for (int i = 1; i < arr.Length; i++) {
				if (arr[i] < min) min = arr[i];
			}
			int count = 0;
			for (int i = 0; i < arr.Length; i++) {
				if (arr[i] > (max + 5) || (arr[i] < (max - 5))) count++;
			}
			Console.WriteLine($"Кількість елементів що відрізняються на 5: {count}");
		}

		static void PrintArray(string text, int[] arr) {
			Console.WriteLine(text + " ");
			foreach (var i in arr) {
				Console.Write(i + " ");
			}
			Console.WriteLine();
		}
		static void Main(string[] args) {

			Console.OutputEncoding = Encoding.UTF8;
			Random random = new Random();
			int[] arr = new int[10];

			for (int i = 0; i < arr.Length; i++) {
				arr[i] = (random.Next(10, 99));
			}
			PrintArray("Test array:", arr);

			int choice = 0;
			Console.Write("Enter task number (1-5): ");
			choice = int.Parse(Console.ReadLine()!);

			switch (choice) {
				case 1: Task1(arr); break;
				case 2: Task2(arr); break;
				case 3: Task3(); break;
				case 4: Task4(); break;
				case 5: Task5(arr); break;
				default: Console.WriteLine("Some error, please try again."); break;
			}

			Console.WriteLine("Bye bye!");
		}
	}
}
