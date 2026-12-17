// See https://aka.ms/new-console-template for more information
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics.Arm;

namespace Classes{
    
    class Program{
        static void Main(){
            Person p1 = new Person();
            System.Console.WriteLine(p1.name);

            p1.SetName("Ravi");
            System.Console.WriteLine(p1.GetName());


        }
    }
}
