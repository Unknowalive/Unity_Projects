// See https://aka.ms/new-console-template for more information
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics.Arm;

namespace Classes{
    
    class Program{
        static void Main(){
            Person p1 = new Person();
            p1.name = "Ravi";
            p1.age = 20;
            p1.Introduce();

            Person p2 = new Person();
            p2.name = "Anil";
            p2.age = 30;
            p2.Introduce();

            var p3 = new Person();
            p3.name = "Mohan";
            p3.age = 40;
            p3.Introduce();

            /* Calculator c1 = new Calculator();
             c1.color = "black";
             c1.price = 1000;
             System.Console.WriteLine(c1.Add(50, -20));
             System.Console.WriteLine(c1.Sub(30, 29));

             var c2 = new Calculator();
             c2.color = "white";
             c2.price = 2000;
             System.Console.WriteLine(c2.Add(39, 9));
             System.Console.WriteLine(c2.Sub(84, 239));
             */

            Calculator c1 = new Calculator();
            c1.color = "black";
            c1.price = 1000;
            System.Console.WriteLine(Calculator.Add(50, -20));
            System.Console.WriteLine(Calculator.Sub(30, 29));

            var c2 = new Calculator();
            c2.color = "white";
            c2.price = 2000;
            System.Console.WriteLine(Calculator.Add(39, 9));
            System.Console.WriteLine(Calculator.Sub(84, 239));

        }
    }
}
