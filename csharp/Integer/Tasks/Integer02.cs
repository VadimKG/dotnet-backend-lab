namespace Integer.Tasks;

public static class Integer02
{
    public static void Run()
    {
        Console.Write("Input M: ");
        int massKg = int.Parse(Console.ReadLine()!);

        int tons = massKg / 1000;
        Console.WriteLine($"Number of complete tons: {tons}");
    }
}