using System;
class InvalidCastException_
{
    static void Main()
    {
        object value = "hi";
        try
        {
            int number = (int)value;
            Console.WriteLine(number);
        }
        catch (InvalidCastException ex)
        {
            Console.WriteLine("Error: the text cannot be converted to int.");
         Console.WriteLine("Details: " + ex.Message);
        }
    }
}    