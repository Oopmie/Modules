//лабораторная работа
////вариант 67


//Console.Write("Введите A:");
//double x = double.Parse(Console.ReadLine()!);
//Console.Write("Введите B:");
//double e1 = double.Parse(Console.ReadLine()!);
//Console.Write("Введите :");
//double e2 = double.Parse(Console.ReadLine()!);
//FazzyNumber fazzyNumber = new FazzyNumber();
//Console.WriteLine(fazzyNumber);

//Console.Write("Введите a:");
//double a = double.Parse(Console.ReadLine()!);
//Console.Write("Введите b:");
//double b = double.Parse(Console.ReadLine()!);
//Complex complex = new Complex();
//Console.WriteLine(complex);


abstract class Pair
{
    public abstract Pair Add(Pair pair);
    public abstract Pair Sub(Pair pair);
    public abstract Pair Mul(Pair pair);
    public abstract Pair Div(Pair pair );
}

class FazzyNumber : Pair
{
    public double x { get; set; }
    public double e1 { get; set; }
    public double e2 { get; set; }

    public FazzyNumber(double x, double e1, double e2)
    {
        this.x = x;
        this.e1 = e1;
        this.e2 = e2;
    }


    public override Pair Add(Pair pair)
    {
        double x = this.x + (pair as FazzyNumber)!.x - this.e1-(pair as FazzyNumber)!.e1;
        double e1 = this.x + (pair as FazzyNumber)!.x;
        double e2 = this.x + (pair as FazzyNumber)!.x + this.e2+(pair as FazzyNumber)!.e2;
        return new FazzyNumber(x, e1, e2) as Pair;
    }

    public override Pair Sub(Pair pair)
    {
        double x = this.x - (pair as FazzyNumber)!.x - this.e1 - (pair as FazzyNumber)!.e1;
        double e1 = this.x - (pair as FazzyNumber)!.x;
        double e2 = this.x - (pair as FazzyNumber)!.x + this.e2 + (pair as FazzyNumber)!.e2;
        return new FazzyNumber(x, e1, e2) as Pair;
    }

    public override Pair Mul(Pair pair)
    {
        double x = this.x * (pair as FazzyNumber)!.x - (pair as FazzyNumber)!.x * (pair as FazzyNumber)!.e1 - this.x * (pair as FazzyNumber)!.e1 + this.e1 * (pair as FazzyNumber)!.e1;
        double e1 = this.x * (pair as FazzyNumber)!.x;
        double e2 = this.x * (pair as FazzyNumber)!.x + (pair as FazzyNumber)!.x * this.e1 + this.x * (pair as FazzyNumber)!.e1 + this.e1 * (pair as FazzyNumber)!.e1;
        return new FazzyNumber(x, e1, e2) as Pair;
    }

    public override Pair Div(Pair pair)
    {
        double x = this.x - (pair as FazzyNumber)!.x - this.e1 - (pair as FazzyNumber)!.e1;
        double e1 = this.x - (pair as FazzyNumber)!.x;
        double e2 = this.x - (pair as FazzyNumber)!.x + this.e2 + (pair as FazzyNumber)!.e2;
        return new FazzyNumber(x, e1, e2) as Pair;
    }
}
}

class Complex : Pair
{
    public double a { get; set; }
    public double b { get; set; }

    public Complex(double a, double b)
    {
        this.a = a;
        this.b = b;
    }

}