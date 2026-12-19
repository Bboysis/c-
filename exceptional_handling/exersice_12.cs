using System;
class ex_12
{ //null exeption referense
    static void Main()
    {
        string name = null;
        try
        {
            Console.WriteLine(name.Length);

        }
        catch (NullReferenceException ex)
        {
            Console.WriteLine("error: the string has no value.");
            Console.WriteLine("detiles: " + ex.Message);
        }
    }
}