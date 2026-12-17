// See https://aka.ms/new-console-template for more information
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics.Arm;

namespace Classes{
    
    class Program{
        static void Main(){
            // Point p1 = new Point() { x = 1, y = 0 };
            // Point p2 = new Point() { x = 1, y = 1 };

            // System.Console.WriteLine(p1.x);
            // System.Console.WriteLine(p1.y);
            // System.Console.WriteLine(p2.x);
            // System.Console.WriteLine(p2.y);

            Line l1 = new Line();
            l1.p1 = new Point() { x = 1, y = 0 };
            l1.p2 = new Point() { x = 1, y = 1 };

            System.Console.WriteLine(l1.p1.x);
            System.Console.WriteLine(l1.p1.y);
            System.Console.WriteLine(l1.p2.x);
            System.Console.WriteLine(l1.p2.y);



        }
    }
}
