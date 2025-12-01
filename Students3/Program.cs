using System;
using System.Collections.Generic;

namespace Students3
{
    class Program
    {
        static List<Student> students = new List<Student>();

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            bool running = true;

            while (running)
            {
                Console.Clear();
                Console.WriteLine("1. Add Student");
                Console.WriteLine("2. View All");
                Console.WriteLine("3. Search");
                Console.WriteLine("4. Update Grade");
                Console.WriteLine("5. Exit");
                Console.Write("Choose: ");

                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    Operations.AddStudent(students);
                }
                else if (choice == "2")
                {
                    Operations.ViewAll(students);
                }
                else if (choice == "3")
                {
                    Operations.SearchStudent(students);
                }
                else if (choice == "4")
                {
                    Operations.UpdateGrade(students);
                }
                else if (choice == "5")
                {
                    running = false;
                }
                else
                {
                    Console.WriteLine("Invalid Choice.");
                    Console.ReadKey();
                }
            }
        }
    }
}