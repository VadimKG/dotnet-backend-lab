namespace Integer.Tasks;

public static class Integer16
{
    public static void Run()
    {
        Console.Write("Input number: ");
        int number = int.Parse(Console.ReadLine()!);

        int hundreds = number / 100;
        int tens = number / 10 % 10;
        int units = number % 10;


        int newNumber = hundreds * 100 + units * 10 + tens;

        Console.WriteLine($"Result: {newNumber}");
    }
}