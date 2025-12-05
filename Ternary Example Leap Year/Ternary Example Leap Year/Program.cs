using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ternary_Example_Leap_Year
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int year;
            Console.WriteLine("Program For Finding Leap Year");
            Console.WriteLine("Enter a Year = ");
            year = Convert.ToInt32(Console.ReadLine());
            string result = (year % 4 == 0 && (year % 100  == 0 || year % 400 == 0)) ? "Leap Year" : "Not Leap Year";
            Console.WriteLine(result);
        }
    }
}
