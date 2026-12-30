namespace Integer.Tasks;

public static class Integer18
{
    public static void Run()
    {
        Console.Write("Input number: ");
        int number = int.Parse(Console.ReadLine()!);

        int result = number / 1000 % 10;

        Console.WriteLine($"Result: {result}");
    }
}