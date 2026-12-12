using System.Runtime.InteropServices;

Console.WriteLine("Hello, World!");

#region MyRegion
/*
int[] arr2 = new int[5];
for (int i = 0; i < arr2.Length; i++) {
	arr2[i] = i*2;
	Console.Write(arr2[i] + " ");
}
for (int i = 0; i < arr2.Length; i++) {
	Console.Write(arr2[i] + " ");
}
Console.WriteLine();

int[] arr3 = [1, 2, 3, 4, 5];
for (int i = 0; i < arr3.Length; i++) {
	Console.Write(arr3[i] + " ");
}
Console.WriteLine();

// int[] arr4 = new int[] {1,2,3,4,5};
int[] arr4 = [1,2,3,4,5];
for (int i = 0; i < arr3.Length; i++) {
	Console.Write(arr4[i] + " ");
}


int[] arr5 = new int [];
for (int i = 0; i < arr5.Length; i++) {
	Console.Write(arr5[i] + " ");
}
Console.WriteLine();
arr5.SetValue(55, 2);
arr5.SetValue(56, 4);

foreach (int elem in arr5) {
	Console.WriteLine(elem + " ");
}
*/
#endregion

#region two dimentional arrays
/*
int[,] tableau = new int[3, 3];

Console.WriteLine($"Length tableau : {tableau.Length}");
for (int i = 0; i < tableau.GetLength(0); i++) {
	for (int j = 0; j < tableau.GetLength(1); j++) {
		tableau[i, j] = i * j + 1;
	}
}
for (int i = 0; i <= tableau.GetUpperBound(0); i++) {
	for (int j = 0; j <= tableau.GetUpperBound(1); j++) {
		Console.Write(tableau[i, j] + " ");
	}
	Console.WriteLine();
}

int[,,] arr7 = new int[3, 3, 3];
int[,,,] arr8 = new int[3, 3, 3, 3];
*/
#endregion

#region Method arrays
int[] arr = [1, 2, 3, 4, 5, 6, 7, 8, 9];
printArray("Original array: ", arr);

int[] temp = (int[]) arr.Clone();
printArray("Clone array: ", temp);

Array.Reverse(arr, 5, 3);
printArray("Reverse array: ", arr);

arr = temp;
printArray("Original array: ", arr);
modifyArray(arr, 5);
printArray("Original array: ", arr);

void modifyArray(int[] arr, int modifier) {
	for (int i = 0; i < arr.Length; i++) {
		arr[i] *= modifier;
	}
}
void printArray(string text, int[] arr) {
	Console.WriteLine(text + " ");
	foreach (var i in arr) {
		Console.Write(i);
	}
	Console.WriteLine();
}
#endregion
