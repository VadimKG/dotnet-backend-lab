namespace Integer.Tasks;

public static class Integer20
{
    public static void Run()
    {
        Console.Write("Input sec: ");
        int sec = int.Parse(Console.ReadLine()!);

        int result = sec / 3600;

        Console.WriteLine($"Result: {result}");
    }
}