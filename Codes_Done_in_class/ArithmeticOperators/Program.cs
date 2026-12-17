// See https://aka.ms/new-console-template for more information


namespace Datatypes{
    class Program{
        static void Main(string[] args){
          /*  int x = 5;
            int y = 2;
            int z = x / y;
            float p = x / y;
            float q = (float)x / (float)y;
            float r = (float) x / y;
            float s = x / (float) y;
            System.Console.WriteLine(z);
            System.Console.WriteLine(p);
            System.Console.WriteLine(q);
            System.Console.WriteLine(r);
            System.Console.WriteLine(s);
            */

            //increment and decrement operators
            int a = 5;
            System.Console.WriteLine("a = " + a);

            int b = a++;
            System.Console.WriteLine("b = " + b);
            System.Console.WriteLine("a = " + a);
            int c = ++a;
            System.Console.WriteLine("a = " + a);
            System.Console.WriteLine("c = " + c);

            int d = b + a++;    //or a++ + b
            System.Console.WriteLine("d = " + d);
            System.Console.WriteLine("a = " + a);

            int e = b + ++a;    //or ++a + b
            System.Console.WriteLine("e = " + e);
            System.Console.WriteLine("a = " + a);


        }
    }
}
