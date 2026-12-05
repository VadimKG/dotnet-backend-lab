namespace Begin;

public class Program
{
    public static void Main()
    {
        Begin2();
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
}