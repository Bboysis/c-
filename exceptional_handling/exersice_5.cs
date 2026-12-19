using System;
class exersice_5_exeptional_handling
{
    static void Main(string[] args)
    {
        int num1, num2;
        byte result;

        num1 = 6;
        num2 = 2;

        try
        {
            result = Convert.ToByte(num1 * num2);
            Console.WriteLine("{0} * {1} = {2}", num1, num2, result);
        }
        catch (OverflowException)
        {
           Console.WriteLine("error: the result is too big for a byte (0 to 255).");

        }
        Console.ReadLine();
    }
}