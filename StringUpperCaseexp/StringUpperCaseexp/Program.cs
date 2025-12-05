using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StringUpperCaseexp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a string: ");
            string input = Console.ReadLine();

            
            string upperCaseString = input.ToUpper();

            Console.WriteLine("The string in uppercase is: {upperCaseString}");
        }
    }
}
