using System;
class ex_17
{
    static void Main()
    {
        try
        {
            try
            {
                Console.Write("enter a number: ");
                int n = int.Parse(Console.ReadLine());
                Console.WriteLine("half of it: " + (n / 2.0));
            }
            catch (FormatException)
            {
                Console.WriteLine("inner catch: thst is not a number ");
                throw;   // i use to send the same error to the outer try
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("outer catch: " + ex.Message);
        }
    }
}