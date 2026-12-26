namespace Begin.Tasks;

public static class Begin27
{
    public static void Run()
    {
        Console.Write("Input A: ");
        double A = double.Parse(Console.ReadLine()!);

        A = A * A;
        Console.WriteLine($"A^2 = {A}");

        A = A * A;
        Console.WriteLine($"A^4 = {A}");

        A = A * A;
        Console.WriteLine($"A^8 = {A}");
    }
}