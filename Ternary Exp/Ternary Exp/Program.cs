using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ternary_Exp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Program for Finding Even or Odd");
            Console.WriteLine("Enter a number: ");

            int num = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine(num % 2 == 0 ? "Even" : "Odd");
        }
    }
}
