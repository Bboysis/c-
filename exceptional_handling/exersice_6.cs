using System;
class exersice_6_exeptional_handling
{
    static void Main()
    {
        try
        {
            Console.Write("enter miles drivern:");
            double miles = double.Parse(Console.ReadLine());
            Console.Write("enter gallons used:");
            double gallons = double.Parse(Console.ReadLine());
            if (gallons <=0)
            {
                Console.WriteLine("gallons must be grater than zero.");
            }
            else
            {
                double mpg = miles / gallons;
                Console.WriteLine("miles per gallon: {0:F1}", mpg);
            } 
        }
        catch (FormatException)
        {
            Console.WriteLine("invalid data. please enter number only.");
        }
    }
}