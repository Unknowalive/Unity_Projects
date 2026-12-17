// See https://aka.ms/new-console-template for more information
namespace Classes{

    public class Vehicle
    {
        // public string make;
        // public int price;

        public virtual void insurance(){
            System.Console.WriteLine("The insurance of a vehicle depends on its type");
            return;
        }
        
    }

    public class car : Vehicle{
        public override void insurance(){
            System.Console.WriteLine("The insurance for a car is more");
        }

    }

    public class bike : Vehicle
    {
        public override void insurance()
        {
            System.Console.WriteLine("The insurance for a bike is less");
        }

    }


}
