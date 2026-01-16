//лабораторная работа
//вариант 67


Console.Write("Введите A:");
double x = double.Parse(Console.ReadLine()!);
Console.Write("Введите B:");
double e1 = double.Parse(Console.ReadLine()!);
Console.Write("Введите :");
double e2 = double.Parse(Console.ReadLine()!);
FazzyNumber fazzyNumber = new FazzyNumber();
Console.WriteLine(fazzyNumber);

Console.Write("Введите a:");
double a = double.Parse(Console.ReadLine()!);
Console.Write("Введите b:");
double b = double.Parse(Console.ReadLine()!);
Complex complex = new Complex(a);
Console.WriteLine(complex);


abstract class Pair
{
    public abstract double Add();
    public abstract double Sub();
    public abstract double Mul();
    public abstract double Div();
}

class FazzyNumber : Pair
{
    public   
}

class Complex : Pair