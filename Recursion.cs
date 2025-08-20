using System;

class Program4
{
    static int Factorial(int n)
    {
        if (n == 0)   // base case
            return 1;
        else
            return n * Factorial(n - 1);  // recursive call
    }

     public static void Recursion_example()
    {
        Console.WriteLine(Factorial(5));  // Output: 120
    }
}

