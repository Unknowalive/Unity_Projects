// See https://aka.ms/new-console-template for more information
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics.Arm;
using System.Runtime.Intrinsics.X86;

namespace Classes{
    
    class Program{
        static void Main(){
            Student s1 = new Student();
            s1.name = "Anil";
            s1.age = 17;
            s1.semester = 7;

            System.Console.WriteLine(s1.name);
            System.Console.WriteLine(s1.age);
            System.Console.WriteLine(s1.semester);

            Student s2 = new Student();
            // s2.name = "Geetha";
            // s2.age = 19;

            System.Console.WriteLine(s2.name);
            System.Console.WriteLine(s2.age);
            System.Console.WriteLine(s2.semester);

            var s3 = new Student(6);
            s3.name = "Raj";
            s3.age = 18;

            System.Console.WriteLine(s3.name);
            System.Console.WriteLine(s3.age);
            System.Console.WriteLine(s3.semester);

            var s4 = new Student("Sunil", 19, 7);
            System.Console.WriteLine(s4.name);
            System.Console.WriteLine(s4.age);
            System.Console.WriteLine(s4.semester);

            Course c1 = new Course();
            c1.name = "Foundations of Immserive Technology";
            c1.id = "CS4285";
            c1.faculty = "Rajesh Tavva";

            Course c2 = new Course();
            c2.name = "Machine Learning";
            c2.id = "CS4286";
            c2.faculty = "XYZ";

            // s1.course_list = new List<Course>();
            s1.course_list.Add(c1);
            s1.course_list.Add(c2);

            // s2.course_list = new List<Course>();
            s2.course_list.Add(c1);

            // s3.course_list = new List<Course>();
            s3.course_list.Add(c2);

        }
    }
}
