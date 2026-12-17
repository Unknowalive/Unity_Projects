// See https://aka.ms/new-console-template for more information
using System;

namespace IfElse{
    class Program{
        static void Main(string[] args){
            string input;
            input = Console.ReadLine();
            //int number = int.Parse(input);
            int number = Convert.ToInt32(input);
            if(number % 2 == 0){
                System.Console.WriteLine("Even");
            }
            else{
                System.Console.WriteLine("Odd");
            }


        }
    }
}

