namespace Integer.Tasks;

public static class Integer11
{
    public static void Run()
    {
        Console.Write("Input number: ");
        int number = int.Parse(Console.ReadLine()!);

        int hundreds = number / 100;
        int tens = number / 10 % 10;
        int units = number % 10;

        int sum = hundreds + tens + units;
        int product = hundreds * tens * units;

        Console.WriteLine($"Sum: {sum}\nThe product: {product}");
    }
}