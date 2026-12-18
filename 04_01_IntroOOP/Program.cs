
Point point = new Point();
point.print();
point.X = 100;




//class MyClass {
//	private int number;
//	private string name;
//	private const float PI = 3.14f;
//	private readonly int id = 10;
//	public MyClass() {
//		id = 100;
//	}

//	void setId(int id) {
//		this->id = id;
//	}

//}

class DerivedClass {

}

class Point {
	private int x;
	public int X {
		get { return x; }
		set {
			if (value > 0)
				x = value;
			else this.x = 0;
		}
	}
	private int y;

	public void print() {
		Console.WriteLine($"X: {x}, Y: {y}");
	}
	public override string ToString() {
		return base.ToString();
	}

}
