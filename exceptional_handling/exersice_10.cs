using System;
class ex_10
{
static void Main()
{
try
//format and overflow
{
Console.Write("Enter a whole number: ");
int y = int.Parse(Console.ReadLine());
Console.WriteLine("You entered " + y);
}
catch (FormatException)
{
Console.WriteLine("Error: that is not a number.");
}
catch (OverflowException)
{
Console.WriteLine("Error: the number is too big or too small for int.");
}
}
}