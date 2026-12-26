namespace Begin.Tasks;

public static class Begin24
{
    public static void Run()
    {
        Console.Write("Input A: ");
        double A = double.Parse(Console.ReadLine()!);

        Console.Write("Input B: ");
        double B = double.Parse(Console.ReadLine()!);

        Console.Write("Input C: ");
        double C = double.Parse(Console.ReadLine()!);

        double E = A;

        A = B;
        B = C;
        C = E;

        Console.WriteLine($"A = {A}\nB = {B}\nC = {C}");
    }
}