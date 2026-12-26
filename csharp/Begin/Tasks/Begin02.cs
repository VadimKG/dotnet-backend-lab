namespace Begin.Tasks;
public static class Begin02
{
    public static void Run()
    {
        Console.Write("Input a: ");
        int a = int.Parse(Console.ReadLine()!);
        Console.WriteLine($"S = {a * a}");
    }
}