namespace Begin.Tasks;

public static class Begin28
{
    public static void Run()
    {
        Console.Write("Input A: ");
        double A = double.Parse(Console.ReadLine()!);

        double A2 = A * A;
        Console.WriteLine($"A^2 = {A2}");

        A = A2 * A;
        Console.WriteLine($"A^3 = {A}");

        A = A * A2;
        Console.WriteLine($"A^5 = {A}");

        A2 = A * A;
        Console.WriteLine($"A^10 = {A}");

        A = A2 * A;
        Console.WriteLine($"A^15 = {A}");
    }
}