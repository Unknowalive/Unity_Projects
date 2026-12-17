// See https://aka.ms/new-console-template for more information
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics.Arm;

namespace Classes{
    
    class Program{
        static void Main(){
            Vehicle v1 = new Vehicle();
            v1.insurance();

            car c1 = new car();
            c1.insurance();

            bike b1 = new bike();
            b1.insurance();
        }
    }
}
