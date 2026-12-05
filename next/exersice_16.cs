 using System;
using System.Numerics;

abstract class Marks
{
    public abstract double getPercentage();

    public static bool IsValidMark(double mark)
    {
        return mark >= 0 && mark <= 100;
    }
}

class A : Marks
{
    private double m1, m2, m3, m4;

    public A(double m1, double m2, double m3, double m4)
    {
        this.m1 = m1;
        this.m2 = m2;
        this.m3 = m3;
        this.m4 = m4;
    }

    public override double getPercentage()
    {
        return (m1 + m2 + m3 + m4) / 400 * 100;
    }
}

class B : Marks
{
    private double m1, m2, m3, m4;

    public B(double m1, double m2, double m3, double m4)
    {
        this.m1 = m1;
        this.m2 = m2;
        this.m3 = m3;
        this.m4 = m4;
    }

    public override double getPercentage()
    {
        return (m1 + m2 + m3 + m4) / 400 * 100;
    }
}

class TestMarks
{
     static double ReadMark(string text)
    {
        double mark;
        Console.Write(text);
        while (!double.TryParse(Console.ReadLine(), out mark) || !Marks.IsValidMark(mark))
        {
            Console.Write("Invalid. Enter a mark from 0 to 100: ");
        }
        return mark;
    }

    static void Main()
    {
        string choice = "";

        while (choice != "3")
        {
            Console.WriteLine();
            Console.WriteLine("1. Student A (4 subjects)");
            Console.WriteLine("2. Student B (4 subjects)");
            Console.WriteLine("3. Exit");
            Console.Write("Choose 1, 2 or 3: ");
            choice = Console.ReadLine();

            if (choice == "1")
            {
                Console.Write("Student name: ");
                string name = Console.ReadLine();

                Marks student = new A(ReadMark("Mark 1: "), ReadMark("Mark 2: "),
                                      ReadMark("Mark 3: "), ReadMark("Mark 4: "));
                Console.WriteLine(name + " percentage: {0:F2}%", student.getPercentage());
            }
            else if (choice == "2")
            {
                Console.Write("Student name: ");
                string name = Console.ReadLine();

                Marks student = new B(ReadMark("Mark 1: "), ReadMark("Mark 2: "),
                                      ReadMark("Mark 3: "), ReadMark("Mark 4: "));
                Console.WriteLine(name + " percentage: {0:F2}%", student.getPercentage());
            }
            else if (choice != "3")
            {
                Console.WriteLine("Please choose 1, 2 or 3.");
            }
        }

        Console.WriteLine("i go to chapter 3 next folder good by.");
    }
}