// See https://aka.ms/new-console-template for more information
namespace Classes{
    
    public class Person{
        private string name;
        private byte age;

        public void SetName(string name){
            if(!String.IsNullOrEmpty(name))
                this.name = name;
        }

        public string GetName(){
            return name;
        }

        
        // public void Introduce(){
        //     System.Console.WriteLine("I am " + name + " and I am " + age + " years old.");
        }

    // }
    
}
