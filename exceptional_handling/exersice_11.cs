using System;
class ex_11//age plus
{
    static void Main()
    {
        try
        {
            Console.Write("enter your age:");
            int age = int.Parse(Console.ReadLine());
            Console.WriteLine("Next year you will be " + (age + 1 ));
         }
        catch (FormatException)
        {
            Console.WriteLine("age is must be number");

        }

        finally
        {
            Console.WriteLine("program finished.");
        }
    }
}