using System;
using System.Runtime.CompilerServices;
class exersise_7
{
       static void Main()
    {
        try
        {
            Console.Write("enter a postive integer: ");
            int n = int.Parse(Console.ReadLine());
            if ( n < 0)
            {
                throw new Exception("negative number");
            }
            Console.WriteLine(Math.Sqrt(n));
        }
        catch (FormatException)
        {
            Console.WriteLine("inavild number");
        }
        catch (OverflowException)
        {
            Console.WriteLine("inavlid number");
        }
        catch (Exception)
        {
            Console.WriteLine("invalid number");
        }
        finally
        {
            Console.WriteLine("GOOD BYE");
        }
    }   
}