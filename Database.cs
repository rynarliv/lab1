using System;
using System.Collections.Generic;
using System.IO;

namespace lab3
{
    class Database
    {
        private string filename;

        public Database(string filename = "persons.txt")
        {
            this.filename = "../../../" + filename;
        }

        public void Save(Student student)
        {
            using (StreamWriter writer = new StreamWriter(filename, true, System.Text.Encoding.UTF8))
            {
                string fullname = student.FirstName + " " + student.LastName;
                writer.WriteLine($"Student {fullname}");
                writer.WriteLine("{");
                writer.WriteLine($"\"Firstname\": \"{student.FirstName}\",");
                writer.WriteLine($"\"Lastname\": \"{student.LastName}\",");
                writer.WriteLine($"\"StudentId\": \"{student.StudentID}\",");
                writer.WriteLine($"\"Course\": \"{student.Course}\",");
                writer.WriteLine($"\"Gender\": \"{student.Gender}\",");
                writer.WriteLine($"\"BirthDate\": \"{student.BirthDate}\"");
                writer.WriteLine("};");
            }
        }


        public List<string> LoadStudentsTxt() { 

            if (!File.Exists(filename)) 
                return new List<string>(); 

            return new List<string>(File.ReadAllLines(filename, System.Text.Encoding.UTF8)); 
        }


        public List<Student> LoadStudentsEntity()
        {
            List<Student> students = new List<Student>();

            if (!File.Exists(filename))
                return students;

            string[] lines = File.ReadAllLines(filename, System.Text.Encoding.UTF8);

            string firstName = "", lastName = "", studentId = "", gender = "", birthDate = "";
            int course = 0;

            foreach (string line in lines)
            {
                string trimmed = line.Trim();

                if (trimmed.StartsWith("\"Firstname\":"))
                    firstName = trimmed.Split('"')[3];
                else if (trimmed.StartsWith("\"Lastname\":"))
                    lastName = trimmed.Split('"')[3];
                else if (trimmed.StartsWith("\"StudentId\":"))
                    studentId = trimmed.Split('"')[3];
                else if (trimmed.StartsWith("\"Course\":"))
                    course = int.Parse(trimmed.Split('"')[3]);
                else if (trimmed.StartsWith("\"Gender\":"))
                    gender = trimmed.Split('"')[3];
                else if (trimmed.StartsWith("\"BirthDate\":"))
                    birthDate = trimmed.Split('"')[3];

                else if (trimmed == "};")
                {
                    Student s = new Student(firstName, lastName, course, studentId, gender, birthDate);
                    students.Add(s);

                    firstName = lastName = studentId = gender = birthDate = "";
                    course = 0;
                }
            }

            return students;
        }

    }

}
