using System;
class ex_18
{
    static int ReadPostiveNumber()
    {
        while (true)
        {
            try
            {
                Console.Write("enter a postive number: ");
                int n = int.Parse(Console.ReadLine());
                if (n <= 0)
                {
                    throw new ArgumentException("the number must be gratre than zero.");

                }
                return n; // b/c valid, leave the loop endiyaderg
            }
            catch (FormatException)
            {
                Console.WriteLine("error: please enter a number. try agsin.");

            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("error: " + ex.Message + " try agin.");
            }
        }
    }
    static void Main()
    {
        int number = ReadPostiveNumber();
        Console.WriteLine("you enterd is: " + number);
         
    }
}