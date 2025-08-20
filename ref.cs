using System;

class Program1
{
    static void DoubleValue(ref int num)
    {
        num = num * 2;
    }

   public static void Ref_example()
    {
        int x = 5;
        DoubleValue(ref x);
        Console.WriteLine(x);  // Output: 10
    }
}
