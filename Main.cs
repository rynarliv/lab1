using System;

namespace lab3
{
    class Program
    {
        static void Main(string[] args)
        {
            Database db = new Database("persons.txt");
            ConsoleMenu menu = new ConsoleMenu(db);

            Console.WriteLine("Program started!");
            menu.Menu();
        }
    }
}
