namespace Begin.Tasks;
public static class Begin04
{
    public static void Run()
    {
        double p = 3.14;
        Console.Write("Input d: ");
        double d = double.Parse(Console.ReadLine()!);

        Console.WriteLine($"L = {p * d}");
    }
}
