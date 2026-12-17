// See https://aka.ms/new-console-template for more information
using System;

namespace ConditionalOperator{
    class Program{
        static void Main(string[] args){
            /* string input1 = Console.ReadLine();
             string input2 = Console.ReadLine();
             int n1 = Convert.ToInt32(input1);
             int n2 = Convert.ToInt32(input2);
             */

            int n1 = Convert.ToInt32(Console.ReadLine());
            int n2 = Convert.ToInt32(Console.ReadLine());

            int max = n1 > n2 ? n1 : n2;

            System.Console.WriteLine("The max number is: " + max);


        }
    }
}

