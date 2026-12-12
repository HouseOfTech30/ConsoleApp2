using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2
{
    public class ValueVsReferenceDemo
    {
        public void Run()
        {
            ValueVsReferenceDemo pro = new ValueVsReferenceDemo();

            //value type
            int i = 10;
            Console.WriteLine($"Before calling methods: {i}"); // 10 99 10
            pro.ValueType(i);
            Console.WriteLine($"After calling ValueType: {i}");

            //reference type
            Student student = new Student { Name = "Alice" }; // Jhon
            Console.WriteLine($"Before calling ReferenceType: {student.Name}");
            pro.ReferenceType(student);
            Console.WriteLine($"After calling ReferenceType: {student.Name}");
        }

        public void ValueType(int i)
        {
            i = 99;
            Console.WriteLine("Call ValueType Method");
        }

        public void ReferenceType(Student student)
        {
            student.Name = "John";
            Console.WriteLine("Call ReferenceType Method");
        }

        public class Student
        {
            public string Name { get; set; }
        }
    }
}
