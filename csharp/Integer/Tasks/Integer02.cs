using System;
using System.Collections.Generic;
using System.Text;

namespace Integer.Tasks
{
    public static class Integer02
    {
        public static void Run()
        {
            Console.Write("Input M: ");
            double m = double.Parse(Console.ReadLine()!);
            Console.WriteLine($"Number of complete kilometers: {m / 1000}");
        }
    }
}
