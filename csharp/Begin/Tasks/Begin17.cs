namespace Begin.Tasks;

public static class Begin17
{
    public static void Run()
    {
        Console.Write("Input A: ");
        double A = double.Parse(Console.ReadLine()!);

        Console.Write("Input B: ");
        double B = double.Parse(Console.ReadLine()!);

        Console.Write("Input C: ");
        double C = double.Parse(Console.ReadLine()!);

        Console.WriteLine($"AC = {C - A}\nBC = {C - B}\nAC + BC = {(C - A) + (C - B)}");
    }
}