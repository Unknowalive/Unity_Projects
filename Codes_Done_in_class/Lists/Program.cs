// See https://aka.ms/new-console-template for more information
using System;
using System.Collections.Generic;

namespace Lists{
    class Program{
        static void Main(string[] args)
        {
            // List<int> numbers = new List<int>() { 1, 2, 3, 4};
            var numbers = new List<int> { 1, 2, 3, 4 };
            numbers.Add(7);
            foreach (var element in numbers)
            {
                System.Console.Write(element + " ");
            }
            System.Console.WriteLine();

            numbers.AddRange(new int[3] { 1, 2, 3 });
            
            System.Console.WriteLine("After adding a range of elements:");
            foreach (var element in numbers)
            {
                System.Console.Write(element + " ");
            }
            System.Console.WriteLine();

            //IndexOf
            System.Console.WriteLine("Index of 1: " + numbers.IndexOf(1));

            //LastIndexOf
            System.Console.WriteLine("Index of last occurrence of 1: " + numbers.LastIndexOf(1));

            //Count
            System.Console.WriteLine("The length of the list is: " + numbers.Count);

            //Remove
          /*  numbers.Remove(1);
            System.Console.WriteLine("After removing 1:");

            foreach (var element in numbers)
            {
                System.Console.Write(element + " ");
            }
            System.Console.WriteLine();
            */

            //Remove all occurrences of an element
          //foreach will not work since u are modifying the list inside the loop; so use for loop
          /*
            foreach(var element in numbers){
                if (element == 1)
                    numbers.Remove(element);
            }
            */

            for(var i=0; i<numbers.Count; i++){
                if(numbers[i] == 1){
                    numbers.Remove(numbers[i]);
                }
            }
            System.Console.WriteLine("After removing all the 1s: ");
            foreach (var element in numbers)
            {
                System.Console.Write(element + " ");
            }
            System.Console.WriteLine();

            //Clear()
            numbers.Clear();
           System.Console.WriteLine("After clearing all the elements:");
            foreach (var element in numbers)
            {
                System.Console.Write(element + " ");
            }
            System.Console.WriteLine();

        }
    }
}

