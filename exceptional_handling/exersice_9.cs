using System;
class sisay //divied by zero
     {
       static void Main()
     {
          try
       {
            Console.Write("Enter the first number: ");
            int a = int.Parse(Console.ReadLine());
            Console.Write("Enter the second number: ");
            int b = int.Parse(Console.ReadLine());
        int result = a / b;
            Console.WriteLine("Result = " + result);

        }
           catch (DivideByZeroException)
       {
        Console.WriteLine("Error: you cannot divide by zero.");
       }
        catch (FormatException)
       {
         Console.WriteLine("Error: please enter whole numbers only.");
  }
    }
     }