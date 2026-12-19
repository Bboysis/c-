using System;
using System.IO;
class file_not_foundexeption
       {
        static void Main()
       {
          try
    {
            Console.Write("Enter the file name: ");
            string fileName = Console.ReadLine();
            string text = File.ReadAllText(fileName);
            Console.WriteLine(text);
    }
        catch (FileNotFoundException)
        {
            Console.WriteLine("Error: the file was not found.");
        }
        catch (ArgumentException)
        {
            Console.WriteLine("Error: the file name is not valid.");//space
        }
        catch (IOException)
        {
            Console.WriteLine("Error: the file could not be read.");//*
        }
        
    }
}