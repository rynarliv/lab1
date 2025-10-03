using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab3
{
    class Student : Person
    {
        public int Course { get; set; }
        public string StudentID { get; set; }
        public string Gender { get; set; }
        public string BirthDate { get; set; }

        public Student(string firstName, string lastName, int course, string studentID, string gender, string birthDate)
            : base(firstName, lastName)
        {
            FirstName = firstName;
            LastName = lastName;

            Course = course;
            StudentID = studentID;
            Gender = gender;
            BirthDate = birthDate;
        }

        public override void Info()
        {
            Console.WriteLine($"Student: {FirstName} {LastName}, Course: {Course}, ID: {StudentID}, Gender: {Gender}, Birth Date: {BirthDate}");
        }

        public void Singing()
        {
            Console.WriteLine($"{FirstName} {LastName} can singing.");
        }
    }

}
