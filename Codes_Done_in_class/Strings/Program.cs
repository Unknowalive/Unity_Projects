// See https://aka.ms/new-console-template for more information
using System;

namespace Arrays{
    class Program{
        static void Main(string[] args){
            string city = "Hyderabad";
            string state = "Telangana";

            string addr = city + ", " + state;

            System.Console.WriteLine(addr);

            string addr2 = string.Format("{0}, {1}", city, state);

            System.Console.WriteLine(addr2);

            string[] a = new string[2] { "Hyderabad", "Telangana" };

            string addr3 = string.Join(", ", a);

            System.Console.WriteLine(addr3);

            string lookup = "Lookup the below paths\nc:\\folder1\\folder2\nc:\\folder3\\folder4";

            System.Console.WriteLine(lookup);

            string lookup2 = @"Lookup the below paths
c:\folder1\folder2
c:\folder3\folder4";

            System.Console.WriteLine(lookup2);

        }
    }
}
