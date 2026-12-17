// See https://aka.ms/new-console-template for more information
namespace Classes{
    
    public class Course{
        public string name;
        public string id;
        public string faculty;
    }
    public class Student{
        public string name;
        public int age;
        public int semester;
        public List<Course> course_list;

        public Student(){
            course_list = new List<Course>();

        }
        public Student(int sem) : this()
        {
            this.semester = sem;
        }

        public Student(string nm, int a, int sem): this(sem)
        {
            this.name = nm;
            this.age = a;
        }

    }
    
}
