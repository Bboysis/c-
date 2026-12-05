using System;
class exersice_4
{
    static void Main()
    {
    
Console.Write("enter grade: ");
int grade = int.Parse(Console.ReadLine()!);
char gradeLetter;
if (grade < 0 || grade >100)
        {
            Console.WriteLine("invalid mark");
            return;
        }
else if (grade >= 90) 
           gradeLetter = 'A';
else if (grade >= 80)  
           gradeLetter = 'B';
else if (grade >= 70) 
            gradeLetter = 'C';
else if (grade >= 60) 
             gradeLetter = 'D';
 else 
             gradeLetter = 'F';            
Console.WriteLine("Letter grade: " + gradeLetter );
    }
}