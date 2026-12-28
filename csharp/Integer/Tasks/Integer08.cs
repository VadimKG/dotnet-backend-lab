namespace Integer.Tasks;

public static class Integer08
{
    public static void Run()
    {
        Console.Write("Input number: ");
        int number = int.Parse(Console.ReadLine()!);

        int tens = number / 10;
        int units = number % 10;

        int n_number = units * 10 + tens;

        Console.WriteLine($"Result: {n_number}");
    }
}