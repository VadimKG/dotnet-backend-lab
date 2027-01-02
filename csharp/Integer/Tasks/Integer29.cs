namespace Integer.Tasks;

public static class Integer29
{
    public static void Run()
    {
        Console.Write("Input A: ");
        int a = int.Parse(Console.ReadLine()!);

        Console.Write("Input B: ");
        int b = int.Parse(Console.ReadLine()!);

        Console.Write("Input C: ");
        int c = int.Parse(Console.ReadLine()!);

        int count = (a / c) * (b / c);
        int s = (a * b) - (c * c * count);

        Console.WriteLine($"Count: {count}\nS = {s}");
    }
}