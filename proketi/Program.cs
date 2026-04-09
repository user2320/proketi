
using proketi.Modules;
using System;
using System.Collections.Generic;

//davaleba 1

namespace StudentSystem
{
    class Program
    {
        static List<Student> students = new List<Student>();

        static void AddStudent()
        {
            Console.Write("Enter name: ");
            string name = Console.ReadLine();

            Console.Write("Enter roll number: ");
            int roll;
            if (!int.TryParse(Console.ReadLine(), out roll))
            {
                Console.WriteLine("Invalid number");
                return;
            }

            Console.Write("Enter grade: ");
            string grade = Console.ReadLine();

            Student s = new Student(name, roll, grade);
            students.Add(s);

            Console.WriteLine("Student added");
        }

        static void ViewStudents()
        {
            if (students.Count == 0)
            {
                Console.WriteLine("No students");
                return;
            }

            foreach (Student s in students)
            {
                s.Show();
            }
        }

        static void FindStudent()
        {
            Console.Write("Enter roll number: ");
            int roll;
            if (!int.TryParse(Console.ReadLine(), out roll))
            {
                Console.WriteLine("Wrong input");
                return;
            }

            foreach (Student s in students)
            {
                if (s.rollNumber == roll)
                {
                    Console.WriteLine("Found:");
                    s.Show();
                    return;
                }
            }

            Console.WriteLine("Not found");
        }

        static void UpdateGrade()
        {
            Console.Write("Enter roll number: ");
            int roll;
            if (!int.TryParse(Console.ReadLine(), out roll))
            {
                Console.WriteLine("Wrong input");
                return;
            }

            foreach (Student s in students)
            {
                if (s.rollNumber == roll)
                {
                    Console.Write("Enter new grade: ");
                    string g = Console.ReadLine();
                    s.grade = g;

                    Console.WriteLine("Updated");
                    return;
                }
            }

            Console.WriteLine("Student not found");
        }

        static void Main(string[] args )
        {
            while (true)
            {
                Console.WriteLine("---- Menu ----");
                Console.WriteLine("1. Add Student");
                Console.WriteLine("2. View Students");
                Console.WriteLine("3. Find Student");
                Console.WriteLine("4. Update Grade");
                Console.WriteLine("5. Exit");

                Console.Write("Choice: ");
                string choice = Console.ReadLine();

                if (choice == "1")
                    AddStudent();
                else if (choice == "2")
                    ViewStudents();
                else if (choice == "3")
                    FindStudent();
                else if (choice == "4")
                    UpdateGrade();
                else if (choice == "5")
                {
                    Console.WriteLine("Bye");
                    break;
                }
                else
                    Console.WriteLine("Try again");
            }
        }
    }
}