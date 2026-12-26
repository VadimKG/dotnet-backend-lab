namespace Begin.Tasks;

public static class Begin06
{
    public static void Run()
    {
        Console.Write("Input a: ");
        double a = double.Parse(Console.ReadLine()!);

        Console.Write("Input b: ");
        double b = double.Parse(Console.ReadLine()!);

        Console.Write("Input c: ");
        double c = double.Parse(Console.ReadLine()!);

        Console.WriteLine($"V = {a * b * c}\nS = {2 * (a * b + a * c + b * c)}");
    }
}