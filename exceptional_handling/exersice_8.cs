using System;

// our own exception class
class InvalidNumberException : Exception
{
    public InvalidNumberException(string message) : base(message)
    {
    }
}

class exersice_8_exepional_handling
{
    // reads an integer from the console in the range [start..end]
    static int ReadNumber(int start, int end)
    {
        string text = Console.ReadLine();
        int number;

        if (!int.TryParse(text, out number))
        {
            throw new InvalidNumberException("'" + text + "' is not a valid integer.");
        }

        if (number < start || number > end)
        {
            throw new InvalidNumberException("The number must be in the range [" + start + ".." + end + "].");
        }

        return number;
    }

    static void Main()
    {
        int[] a = new int[10];
        int previous = 1;   // 1 < a1 < a2 < ... < a10 < 100

        try
        {
            for (int i = 0; i < 10; i++)
            {
                Console.Write("a" + (i + 1) + " = ");
                a[i] = ReadNumber(previous + 1, 99);
                previous = a[i];
            }

            Console.WriteLine("You entered: " + string.Join(" ", a));
        }
        catch (InvalidNumberException ex)
        {
            Console.WriteLine("Invalid Number: " + ex.Message);
        }
    }
}