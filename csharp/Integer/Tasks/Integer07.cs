using System.Globalization;

namespace Integer.Tasks;

public static class Integer07
{
    public static void Run()
    {
        Console.Write("Input number: ");
        int number = int.Parse(Console.ReadLine()!);

        int tens = number / 10;
        int units = number % 10;

        int sum = tens + units;
        int product = tens * units;

        Console.WriteLine($"Sum: {sum}\nProduct: {product}");
    }
}