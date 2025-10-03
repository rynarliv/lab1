using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace lab3
{
    class ConsoleMenu
    {
        private Database db;

        public ConsoleMenu(Database database)
        {
            db = database;
        }

        public void AddStudent()
        {
            Console.Write("Enter first name: ");
            string firstname = Console.ReadLine();

            Console.Write("Enter last name: ");
            string lastname = Console.ReadLine();

            Console.Write("Enter gender (M/F): ");
            string gender = Console.ReadLine().ToUpper();

            if (!Regex.IsMatch(gender, "M|F"))
            {
                Console.WriteLine("Wrong format");
                return;
            }

            Console.Write("Enter course: ");
            if (!int.TryParse(Console.ReadLine(), out int course))
            {
                Console.WriteLine("Wrong format");
                return;
            }

            Console.Write("Enter ID (AA 00000000): ");
            string studentID = Console.ReadLine();

            if (!Regex.IsMatch(studentID, @"^[A-Z]{2} \d{8}$"))
            {
                Console.WriteLine("Wrong format");
                return;
            }

            Console.Write("Enter Birth Date: ");
            string birthDate = Console.ReadLine();

            if (!Regex.IsMatch(birthDate, @"^\d{2}-\d{2}-\d{4}$"))
            {
                Console.WriteLine("Wrong format");
                return;
            }

            Student student = new Student(firstname, lastname, course, studentID, gender, birthDate);

            db.Save(student);

            Console.WriteLine("Student is added");
        }


        public void LoadFromFile()
        {
            var data = db.LoadStudentsTxt();
            Console.WriteLine("Downloaded from file: ");
            foreach (var line in data)
            {
                Console.WriteLine(line);
            }
        }

        public void CountStudents()
        {
            var data = db.LoadStudentsEntity();
            int count = 0;
            foreach (var s in data)
            {
                if (s.Course == 3 && s.Gender.ToUpper() == "M" && Regex.IsMatch(s.BirthDate, @"^(0[1-9]|[12][0-9]|3[01])\-(06|07|08)\-\d{4}$"))
                {
                    count++;
                }
            }
            Console.WriteLine($"Result: {count}");
        }

        public void Menu()
        {
            while (true)
            {
                Console.WriteLine("1. Add student");
                Console.WriteLine("2. Download from file");
                Console.WriteLine("3. Count the Students (M, 3 course, birthday in summer)");
                Console.WriteLine("4. Exit");

                Console.Write("Your choice: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": AddStudent(); break;
                    case "2": LoadFromFile(); break;
                    case "3": CountStudents(); break;
                    case "4": return;
                    default: Console.WriteLine("Wrong choice!"); break;
                }
            }
        }
    }
}