using System.Text;

string str = "Hello";
Console.WriteLine($"Size: {str.Length}");

str += "Bla";
str += "Bla";
str += "Bla";
str += "Bla";
str += "Bla";
str += "Bla";
str += "Bla";
str += "Bla";
str += "Bla";
str += "Bla";

Console.WriteLine(str);

StringBuilder builder = new StringBuilder();
Console.WriteLine($"Size: {builder.Length}");
Console.WriteLine($"Capacity: {builder.Capacity}");


builder.Append("Hello");
builder.Append("Hello");
builder.Append("Hello");
builder.Append("Hello");
builder.AppendLine("Hello");
Console.WriteLine(builder);

Console.WriteLine($"Size: {builder.Length}");
Console.WriteLine($"Capacity: {builder.Capacity}");

string s1 = "Hello";
s1 = "hella";


foreach (var letter in s1) {
	Char.IsLower(letter);
}

