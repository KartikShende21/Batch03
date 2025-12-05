using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace String_Concat_Exp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Manipulation manipulationObj = new Manipulation();

            Console.WriteLine("Enter how you wanna greet the user: ");
            string name = Console.ReadLine();

            Console.WriteLine("Enter the name of user: ");
            string greeting = Console.ReadLine();

            Console.WriteLine("Concat: " + manipulationObj.ConcatString(greeting, name));
        }
    }
}
