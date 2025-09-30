using System;

namespace ConsoleApp20
{
    class Program
    {
        static void Main(string[] args)
        {
            try { Console.Write("Enter a number:"); int k = Int32.Parse(Console.ReadLine()); } catch (OverflowException caught) { Console.WriteLine(caught.Message); } 
        }
    }
}
