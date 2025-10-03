using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab3
{
    class Astronaut : Person
    {
        public Astronaut(string firstName, string lastName)
            : base(firstName, lastName)
        {
        }

        public override void Info()
        {
            Console.WriteLine($"Astronaut: {FirstName} {LastName}");
        }

        public void FlyIntoSpace()
        {
            Console.WriteLine($"{FirstName} {LastName} fly into space.");
        }

        public void Singing()
        {
            Console.WriteLine($"{FirstName} {LastName} singing in a space.");
        }
    }

}
