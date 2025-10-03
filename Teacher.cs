using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab3
{
    class Teacher : Person
    {
        public Teacher(string firstName, string lastName)
            : base(firstName, lastName)
        {
        }

        public override void Info()
        {
            Console.WriteLine($"Teacher: {FirstName} {LastName}");
        }

        public void Teach()
        {
            Console.WriteLine($"{FirstName} {LastName} teach.");
        }

        public void Singing()
        {
            Console.WriteLine($"{FirstName} {LastName} singing in a space.");
        }
    }
}
