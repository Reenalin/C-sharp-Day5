
using System;

class Program
{
    static void Greet(string name)   // method with parameter
    {
        Console.WriteLine("Hello, " + name);
    }

    static void Main()
    {
        Greet("Reena");  // calling method
        Program1.Ref_example();
        Program2.out_example();
        Program3.overloading_example();
        Program4.Recursion_example();
    }
}
