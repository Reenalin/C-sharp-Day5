using System;

class Program3
{
    static int Add(int a, int b)         // version 1
    {
        return a + b;
    }

    static double Add(double a, double b) // version 2
    {
        return a + b;
    }

    public static void overloading_example()
    {
        Console.WriteLine(Add(5, 10));     // Calls int version → 15
        Console.WriteLine(Add(2.5, 3.5));  // Calls double version → 6.0
    }
}

