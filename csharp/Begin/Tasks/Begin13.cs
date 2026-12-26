namespace Begin.Tasks;

public static class Begin13
{
    public static void Run()
    {
        Console.Write("Input R1: ");
        double R1 = double.Parse(Console.ReadLine()!);

        Console.Write("Input R2: ");
        double R2 = double.Parse(Console.ReadLine()!);

        double p = 3.14;

        if (R1 < R2)
            Console.WriteLine("R1 should be greater than R2");

        else
        {
            double S1 = p * Math.Pow(R1, 2);
            double S2 = p * Math.Pow(R2, 2);
            Console.WriteLine($"S1 = {S1}\nS2 = {S2}\nS3 = {S1 - S2}");
        }
    }
}