namespace Begin.Tasks;
public static class Begin01
{
    public static void Run()
    {
        Console.Write("Input a: ");
        int a = int.Parse(Console.ReadLine()!);
        Console.WriteLine($"P = {4 * a}");
    }
}