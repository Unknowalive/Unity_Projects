// See https://aka.ms/new-console-template for more information


namespace Datatypes{
    class Program{
        static void Main(string[] args){
            /* int n1 = 2000;
             System.Console.WriteLine(n1);
             byte n2 = (byte)n1;
             System.Console.WriteLine(n2);
             */

            /* float x = 5.2f;
             int y = (int)x;
             System.Console.WriteLine(y);
             */

            string name = "1234092";
            int n1 = Convert.ToInt32(name);
            System.Console.WriteLine(n1);
            int n2 = int.Parse(name);
            System.Console.WriteLine(n2);
            
        }
    }
}
