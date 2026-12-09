using System.Runtime.ExceptionServices;

namespace Begin;

public class Program
{
    public static void Main()
    {
        Begin10();
    }

    public static void Begin1()
    {
        Console.Write("Input a: ");
        int a = int.Parse(Console.ReadLine()!);
        Console.WriteLine($"P = {4 * a}");
    }

    public static void Begin2()
    {
        Console.Write("Input a: ");
        int a = int.Parse(Console.ReadLine()!);
        Console.WriteLine($"S = {a * a}");
    }

    public static void Begin3()
    {
        Console.Write("Input a: ");
        int a = int.Parse(Console.ReadLine()!);

        Console.Write("Input b: ");
        int b = int.Parse(Console.ReadLine()!);

        Console.WriteLine($"S = {a * b}");
        Console.WriteLine($"P = {2 * (a + b)}");
    }

    public static void Begin4()
    {
        double p = 3.14;
        Console.Write("Input d: ");
        double d = double.Parse(Console.ReadLine()!);

        Console.WriteLine($"L = {p * d}");
    }

    public static void Begin5()
    {
        Console.Write("Input a: ");
        int a = int.Parse(Console.ReadLine()!);

        Console.WriteLine($"V = {Math.Pow(a, 3)}\nS = {6 * Math.Pow(a, 2)}");
    }

    public static void Begin6()
    {
        Console.Write("Input a: ");
        double a = double.Parse(Console.ReadLine()!);

        Console.Write("Input b: ");
        double b = double.Parse(Console.ReadLine()!);

        Console.Write("Input c: ");
        double c = double.Parse(Console.ReadLine()!);

        Console.WriteLine($"V = {a * b * c}\nS = {2 * (a * b + a * c + b * c)}");
    }

    public static void Begin7()
    {
        Console.Write("input R: ");
        double R = double.Parse(Console.ReadLine()!);
        double p = 3.14;

        Console.WriteLine($"L = {2 * p * R}\nS = {p * Math.Pow(R, 2)}");
    }

    public static void Begin8()
    {
        Console.Write("Input a: ");
        double a = double.Parse(Console.ReadLine()!);

        Console.Write("Input b: ");
        double b = double.Parse(Console.ReadLine()!);

        Console.WriteLine($"AVG = {(a + b) / 2}");
    }

    public static void Begin9()
    {
        Console.Write("Input a: ");
        double a = double.Parse(Console.ReadLine()!);

        Console.Write("Input b: ");
        double b = double.Parse(Console.ReadLine()!);

        Console.WriteLine($"AVG = {Math.Sqrt(a * b)}");
    }

    public static void Begin10()
    {
        Console.Write("Input 1 number: ");
        double first = double.Parse(Console.ReadLine()!);

        Console.Write("Input 2 number: ");
        double second = double.Parse(Console.ReadLine()!);

        Console.WriteLine($"Sum = {Math.Pow(first, 2) + Math.Pow(second, 2)}\nDifference = {Math.Pow(first, 2) - Math.Pow(second, 2)}\nProduct = {Math.Pow(first, 2) * Math.Pow(second, 2)}\nQuotient = {Math.Pow(first, 2) / Math.Pow(second, 2)}");
    }

    public static void Begin11()
    {
        Console.Write("Input 1 number: ");
        double first = double.Parse(Console.ReadLine()!);

        Console.Write("Input 2 number: ");
        double second = double.Parse(Console.ReadLine()!);

        Console.WriteLine($"Sum = {Math.Abs(first) + Math.Abs(second)}\nDifference = {Math.Abs(first) - Math.Abs(second)}\nProduct = {Math.Abs(first) * Math.Abs(second)}\nQuotient = {Math.Abs(first) / Math.Abs(second)}");
    }

    public static void Begin12()
    {
        Console.Write("Input a: ");
        double a = double.Parse(Console.ReadLine()!);

        Console.Write("Input b: ");
        double b = double.Parse(Console.ReadLine()!);

        double c = Math.Sqrt(Math.Pow(a, 2) + Math.Pow(b, 2));
        Console.WriteLine($"c = {c}\nP = {a + b + c}");
    }
}