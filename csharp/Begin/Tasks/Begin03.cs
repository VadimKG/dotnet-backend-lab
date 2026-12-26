namespace Begin.Tasks;

public static class Begin03
{
    public static void Run()
    {
        Console.Write("Input a: ");
        int a = int.Parse(Console.ReadLine()!);

        Console.Write("Input b: ");
        int b = int.Parse(Console.ReadLine()!);

        Console.WriteLine($"S = {a * b}");
        Console.WriteLine($"P = {2 * (a + b)}");
    }
}