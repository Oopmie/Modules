//Лаба 1

Console.Write("Введите ширину прямоугольника:");
double height = double.Parse(Console.ReadLine()!);
Console.Write("Введите длину прямоугольника:");
double width = double.Parse(Console.ReadLine()!);
Rectangle rectangle = new Rectangle(width, height);
Console.WriteLine(rectangle);

Console.Write("Введите радиус окружности:");
double radius = double.Parse(Console.ReadLine()!);
Circle circle = new Circle(radius);
Console.WriteLine(circle);

Console.Write("Введите высоту цилиндра:");
double h = double.Parse(Console.ReadLine()!);
Cylinder cylinder = new Cylinder(circle, h);
Console.WriteLine(cylinder);
abstract class Figure
{
    public abstract double getArea();
    public abstract double getPerimetr();
}
class Rectangle : Figure
{
    private double width;
    private double height;
    public double Width
    {
        get { return width; }
        set { if (value > 0) width = value; }
    }
    public double Height
    {
        get { return height; }
        set { if (value > 0) height = value; }
    }
    public Rectangle(double width, double height)
    {
        this.width = width;
        this.height = height;
    }
    public override double getArea() => width * height;
    public override double getPerimetr() => 2 * (height + width);

    public override string? ToString()
    {
        return $"Прямоугольник длиной {height} и шириной {width} имеет площадь " +
            $"{getArea():F2} и периметр {getPerimetr():F2}";
    }
}
class Circle : Figure
{
    private double radius;
    public Circle(double radius)
    {
        this.radius = radius;
    }
    public double Radius
    {
        get { return radius; }
        set { if (value > 0) radius = value; }
    }
    public override double getArea() => Math.PI * radius * radius;
    public override double getPerimetr() => 2 * Math.PI * radius;
    public override string? ToString()
    {
        return $"Окружность радиусом {radius} имеет площадь " +
            $"{getArea():F2} и периметр {getPerimetr():F2}";
    }
}

class Cylinder : Figure
{
    public Circle? Circle { get; set; }
    private double height;

    public Cylinder(Circle? circle, double height)
    {
        Circle = circle;
        this.height = height;
    }

    public double Height
    {
        get => height;
        set { if (value > 0) height = value; }
    }
    public override double getArea() => 2 * Math.PI * (height + Circle!.Radius);
    public override double getPerimetr() => 2 * (2 * Circle!.Radius + height);
    public override string? ToString()
    {
        return $"Цилиндр радиусом основания {Circle!.Radius} и высотой {height} имеет площадь {getArea():F2} и периметр сечения {getPerimetr():F2}";
    }
}




//Лаба 2

//Complex z1=new Complex(1, 2);
//Complex z2=new Complex(2, 8);
//Complex z3=z1+z2;
//Console.WriteLine(z3);
//Complex z4 = z1 - z2;
//Console.WriteLine(z4);
//Complex z5 = z1 * z2;
//Console.WriteLine(z5);
//Console.WriteLine(z4==z5);
Person[] person = new Person[4];
person[0] = new Person("One");
person[1] = new Person("Two");
person[2] = new Person("Three");
person[3] = new Person("Four");
Company company = new Company(person);
Person p = company[2];
Console.WriteLine(p.Name);
class Complex
{
    public double Re { get; set; }
    public double Im { get; set; }
    public Complex(double re, double im)
    {
        Re = re;
        Im = im;
    }
    public override string? ToString()
    {
        return "Z=" + Re + ((Im >= 0) ? "+" : "") + Im + "i";
    }
    public static Complex operator +(Complex x, Complex y)
    {
        return new Complex(x.Re + y.Re, x.Im + y.Im);
    }
    public static Complex operator -(Complex x, Complex y)
    {
        return new Complex(x.Re - y.Re, x.Im - y.Im);
    }
    public static Complex operator *(Complex x, Complex y)
    {
        return new Complex(x.Re * y.Re - x.Im * y.Im, x.Re * y.Im - y.Re * x.Im);
    }
    public static bool operator ==(Complex x, Complex y)
    {
        return x.Re == y.Re && x.Im == y.Im;
    }
    public static bool operator !=(Complex x, Complex y)
    {
        return (x.Re != y.Re && x.Im == y.Im) ||
                (x.Re == y.Re && x.Im != y.Im) ||
                (x.Re != y.Re && x.Im != y.Im);
    }
}
class Person
{
    public string? Name { get; set; }
    public Person(string? name) => Name = name;
}
class Company
{
    private Person[]? personal;
    public Company(Person[]? _personal) => this.personal = _personal;
    public Person this[int index]
    {
        get
        {
            if (index >= 0 && index < personal!.Length)
                return personal![index];
            else
                throw new ArgumentOutOfRangeException();
        }
        set
        {
            if (index >= 0 && index < personal!.Length) personal![index] = value;
        }
    }
}