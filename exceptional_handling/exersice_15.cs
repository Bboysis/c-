using System;
class ex_15
{
    static void CheckAge(int age)
    {//create error myself when a method find bad date so be catch yyzewal errorun
        if (age < 0 || age > 120)
        {
            throw new ArgumentException("Age must be between 0 and 120.");
        }
        Console.WriteLine("Age " + age + " is valid.");
    }
    static void Main()
    {
        try
        {
            Console.Write("Enter your age: ");
            int age = int.Parse(Console.ReadLine());
            CheckAge(age);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
        catch (FormatException)
        {
         Console.WriteLine("Error: age must be a number.");
}
}
}   