using System;
using System.Linq.Expressions;
class exersice_4_exeptinal_handling
{
    static void Main(string[] args)
    {
        string[] list = new string[5];
        list[0] = "sunday";
        list[1] = "Monday";
        list[2] = "Tusday";
        list[3] = "Wensday";
        list[4] = "Thursday";

        try
        {
            for (int i = 0; i <= 5; i++)
            {
                Console.WriteLine(list[i].ToString());
            }
        }
            catch (IndexOutOfRangeException ex)
            {
                Console.WriteLine("error: the index is outside the array. " + ex.Message);
            }
            finally
        {
            Console.WriteLine("finished printing.");

        }
        Console.ReadLine();
        }

    }