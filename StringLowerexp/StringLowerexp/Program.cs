using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StringLowerexp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a string: ");
            string input = Console.ReadLine();

            
            string lowerCaseString = input.ToLower();

            Console.WriteLine($"The string in lowercase is: {lowerCaseString}");
        }
    }
}
