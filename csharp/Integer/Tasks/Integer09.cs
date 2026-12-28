namespace Integer.Tasks;

public static class Integer09
{
    public static void Run()
    {
        Console.Write("Input number: ");
        int number = int.Parse(Console.ReadLine()!);

        int hundreds = number / 100;

        Console.WriteLine($"Result: {hundreds}");
    }
}