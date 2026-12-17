// See https://aka.ms/new-console-template for more information
using System;

namespace ForEachLoop{
    class Program{
        static void Main(string[] args){
            int[] a = new int[5] { 4, 2, 5, 0, -3 };
           /* for (var i = 0; i < 5; i++)
            {
                System.Console.WriteLine(a[i]);
            }
            */

            foreach(var element in a){
                System.Console.WriteLine(element);
            }

            string city = "Hyderabad";

            foreach(var element in city){
                System.Console.WriteLine(element);
            }


        }
    }
}

