namespace Begin.Tasks;

public static class Begin22
{
    public static void Run()
    {
        int A = 1;
        int B = 2;
        int C;

        C = B;
        B = A;
        A = C;

        Console.WriteLine($"A = {A}\nB = {B}");
        return;
    }
}