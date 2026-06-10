using System;
using static System.Console;
using class_Definition;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            TestClass.Method1();
        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine($"Catch в Main : {ex.Message}");
        }
        finally
        {
            Console.WriteLine("Блок finally в Main");
        }
        Console.WriteLine("Конец метода Main");
    }
}