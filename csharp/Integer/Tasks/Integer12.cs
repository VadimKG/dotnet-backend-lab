namespace Integer.Tasks;

public static class Integer12
{
    public static void Run()
    {
        Console.Write("Input number: ");
        int number = int.Parse(Console.ReadLine()!);

        int hundreds = number / 100;
        int tens = number / 10 % 10;
        int units = number % 10;

        int newNumber = units * 100 + tens * 10 + hundreds;

        Console.WriteLine($"Result: {newNumber}");
    }
}