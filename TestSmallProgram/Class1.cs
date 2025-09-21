using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestSmallProgram
{
    // Online C# Editor for free
    // Write, Edit and Run your C# code using C# Online Compiler

    public class Student
    {
        public string name;

        public Student()
        {
            Console.WriteLine("I am student");
        }
    }

    public class ExStudent : Student
    {
        public int YearOfPassing;

        public ExStudent()
        {
            Console.WriteLine("I am ExStudent");
            YearOfPassing = 2000;
        }
    }

    public class HelloWorld
    {
        public static void Main(string[] args)
        {
            Student s1 = new Student();
            Console.WriteLine(s1.name);

            ExStudent s = new ExStudent();
            Console.WriteLine(s.name);
            Console.WriteLine(s.YearOfPassing);

            Student s2 = new ExStudent();
            Console.WriteLine(s2.name);



            Console.ReadKey();
        }
    }


}
