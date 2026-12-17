// See https://aka.ms/new-console-template for more information
using System;


namespace DoWhileLoop
{
    class Program
    {
        static void Main(string[] args)
        {
            var i = 1;
            do
            {
                System.Console.WriteLine(i);
                i++;
            } while (i <= 10);
        }
    }
}

