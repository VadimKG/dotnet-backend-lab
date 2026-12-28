namespace Integer.Tasks;

public static class Integer10
{
    public static void Run()
    {
        Console.Write("Input number: ");
        int number = int.Parse(Console.ReadLine()!);

        int tens = number / 10 % 10;
        int units = number % 10;

        Console.WriteLine($"Units: {units}\nTens: {tens}");
    }
}