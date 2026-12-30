namespace Integer.Tasks;

public static class Integer17
{
    public static void Run()
    {
        Console.Write("Input number: ");
        int number = int.Parse(Console.ReadLine()!);

        int result = number / 100 % 10;

        Console.WriteLine($"Result: {result}");
    }
}