// See https://aka.ms/new-console-template for more information


namespace Datatypes{
    class Program{
        static void Main(string[] args){
            int x = 4;
            int y = 5;
            System.Console.WriteLine(x);
            System.Console.WriteLine(x+=y);

            System.Console.WriteLine(x!=y && x==y);
            System.Console.WriteLine(!(x>=y));
            
            System.Console.WriteLine(5&2);
            System.Console.WriteLine(5 | 2);
        }
    }
}
