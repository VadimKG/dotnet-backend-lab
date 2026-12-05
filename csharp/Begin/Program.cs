namespace Begin;

public class Program
{
    public static void Main()
    {
        Begin3();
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
}