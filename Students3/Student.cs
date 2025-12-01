using System;

namespace Students3
{
    public class Person
    {
        public string Name { get; set; }
    }

    public class Student : Person
    {
        public int RollNumber { get; set; }
        public char Grade { get; set; }

        public Student(string name, int rollNumber, char grade)
        {
            Name = name;
            RollNumber = rollNumber;
            Grade = grade;
        }

        public override string ToString()
        {
            return "Name: " + Name + " | ID: " + RollNumber + " | Grade: " + Grade;
        }
    }
}