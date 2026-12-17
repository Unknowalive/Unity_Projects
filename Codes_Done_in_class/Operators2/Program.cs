// See https://aka.ms/new-console-template for more information
using System;

namespace Operators{
    class Program{
        static void Main(string[] args){
            var a = 9;
            var b = 15;
            var name = "Hyd";
            System.Console.WriteLine(a + ++b);
            System.Console.WriteLine(a+name);
            System.Console.WriteLine(a<<2);
            System.Console.WriteLine(b>a);
            //System.Console.WriteLine(a&&b);
            System.Console.WriteLine(b>a && b<=a);

            bool x = true;
            System.Console.WriteLine(x);

            System.Console.WriteLine(a);
            System.Console.WriteLine(b);

            System.Console.WriteLine(!(a>=b));
            System.Console.WriteLine(a&b);
            System.Console.WriteLine(a|b);

        }
    }
}
