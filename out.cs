using System;

class Program2
{
    static void Divide(int a, int b, out int quotient, out int remainder)
    {
        quotient = a / b;
        remainder = a % b;
    }

   public static void out_example()
    {
        int q, r;   // not initialized
        Divide(10, 3, out q, out r);
        Console.WriteLine($"Quotient: {q}, Remainder: {r}");
    }
}
