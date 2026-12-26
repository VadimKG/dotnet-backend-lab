namespace Begin.Tasks;

public static class Begin08
{
    public static void Run()
    {
        Console.Write("Input a: ");
        double a = double.Parse(Console.ReadLine()!);

        Console.Write("Input b: ");
        double b = double.Parse(Console.ReadLine()!);

        Console.WriteLine($"AVG = {(a + b) / 2}");
    }
}