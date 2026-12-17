// See https://aka.ms/new-console-template for more information
using System;

namespace Arrays{
    class Program{
        static void Main(string[] args){
            int[] a = new int[3] { 1, 2, 3 };
            System.Console.WriteLine(a[0]);
            System.Console.WriteLine(a[1]);
            System.Console.WriteLine(a[2]);

            var b = new int[3];
            b = a;
            b[1] = 5;
            System.Console.WriteLine(a[0]);
            System.Console.WriteLine(a[1]);
            System.Console.WriteLine(a[2]);


        }
    }
}
