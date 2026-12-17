// See https://aka.ms/new-console-template for more information
using System;

namespace ArrayMethods{
    class Program{
        static void Main(string[] args){
            int[] a = new int[6] { 20, 15, -100, 8, 2, 7 };

            // Length
            System.Console.WriteLine("The length of the array a is: " + a.Length);

            int key = 8;

            // IndexOf()
            System.Console.WriteLine("The index of the key " + key + " is: " + Array.IndexOf(a, key));

            //Clear()
            Array.Clear(a,2,3);

            System.Console.WriteLine("Elements in array a:");
            foreach(var element in a){
                System.Console.WriteLine(element);
            }

            //Copy
            var copy_of_a = new int[6];
            Array.Copy(a, copy_of_a, 3);

            System.Console.WriteLine("Elements in array copy_of_a:");
            foreach (var element in copy_of_a)
            {
                System.Console.WriteLine(element);
            }

            //Sort()
            Array.Sort(a);

            System.Console.WriteLine("Elements in array a after sorting:");
            foreach (var element in a)
            {
                System.Console.WriteLine(element);
            }

            //Reverse()
            Array.Reverse(a);
            System.Console.WriteLine("Elements in array a after reversing:");
            foreach (var element in a)
            {
                System.Console.WriteLine(element);
            }


        }
    }
}
