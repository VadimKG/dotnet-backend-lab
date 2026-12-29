namespace Integer.Tasks;

public static class Integer14
{
    public static void Run()
    {
        Console.Write("Input number: ");
        int number = int.Parse(Console.ReadLine()!);

        int hundreds = number / 100;
        int tens = number / 10 % 10;
        int units = number % 10;

        int result = units * 100 + hundreds * 10 + tens;

        Console.WriteLine($"Result: {result}");
    }
}