using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ternary_Example_Positive_and_Negative_numbers
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num;
            Console.WriteLine("Finding Number is Positive or Negative");
            Console.WriteLine("Enter a Number = ");
            num = Convert.ToInt32(Console.ReadLine());
            string result = (num >= 0) ? "Positive" : "Negative";
            Console.WriteLine("Number is" + result);
        }
    }
}
