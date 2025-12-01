using System;
using System.Collections.Generic;

namespace Students3
{
    public static class Operations
    {
        public static void AddStudent(List<Student> students)
        {
            Console.Clear();
            Console.WriteLine("--- ADD STUDENT ---");

            Console.Write("Enter Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter Roll Number (6 digits): ");
            string numberInput = Console.ReadLine();
            int rollNo;

            if (int.TryParse(numberInput, out rollNo) == false)
            {
                Console.WriteLine("Invalid! Must be a number.");
                Console.ReadKey();
                return;
            }

            if (rollNo < 100000 || rollNo > 999999)
            {
                Console.WriteLine("Invalid! Must be 6 digits.");
                Console.ReadKey();
                return;
            }

            foreach (Student s in students)
            {
                if (s.RollNumber == rollNo)
                {
                    Console.WriteLine("Error! Student already exists.");
                    Console.ReadKey();
                    return;
                }
            }

            char grade = ' ';
            bool validGrade = false;

            while (validGrade == false)
            {
                Console.Write("Enter Grade (A, B, C, D, F): ");
                string input = Console.ReadLine().ToUpper();

                if (input == "A" || input == "B" || input == "C" || input == "D" || input == "F")
                {
                    grade = char.Parse(input);
                    validGrade = true;
                }
                else
                {
                    Console.WriteLine("Invalid Grade. Try again.");
                }
            }

            Student newStudent = new Student(name, rollNo, grade);
            students.Add(newStudent);
            Console.WriteLine("Success!");
            Console.ReadKey();
        }

        public static void ViewAll(List<Student> students)
        {
            Console.Clear();
            Console.WriteLine("--- ALL STUDENTS ---");

            if (students.Count == 0)
            {
                Console.WriteLine("No students yet.");
            }

            foreach (Student s in students)
            {
                Console.WriteLine(s.ToString());
            }
            Console.ReadKey();
        }

        public static void SearchStudent(List<Student> students)
        {
            Console.Clear();
            Console.Write("Enter Roll Number to Search: ");
            string input = Console.ReadLine();
            int searchId;

            if (int.TryParse(input, out searchId))
            {
                bool found = false;

                foreach (Student s in students)
                {
                    if (s.RollNumber == searchId)
                    {
                        Console.WriteLine("FOUND: " + s.ToString());
                        found = true;
                        break;
                    }
                }

                if (found == false)
                {
                    Console.WriteLine("Student not found.");
                }
            }
            else
            {
                Console.WriteLine("Invalid Number.");
            }
            Console.ReadKey();
        }

        public static void UpdateGrade(List<Student> students)
        {
            Console.Clear();
            Console.Write("Enter Roll Number to Update: ");
            string idInput = Console.ReadLine();
            int searchId;

            if (int.TryParse(idInput, out searchId))
            {
                foreach (Student s in students)
                {
                    if (s.RollNumber == searchId)
                    {
                        Console.WriteLine("Current Grade: " + s.Grade);
                        Console.Write("Enter New Grade (A-F): ");
                        string input = Console.ReadLine().ToUpper();

                        if (input == "A" || input == "B" || input == "C" || input == "D" || input == "F")
                        {
                            s.Grade = char.Parse(input);
                            Console.WriteLine("Updated!");
                        }
                        else
                        {
                            Console.WriteLine("Invalid Grade.");
                        }
                        Console.ReadKey();
                        return;
                    }
                }
                Console.WriteLine("Student not found.");
            }
            else
            {
                Console.WriteLine("Invalid Number.");
            }
            Console.ReadKey();
        }
    }
}