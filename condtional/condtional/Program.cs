using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace condtional
{
    internal class Program
    {
        static void Main(string[] args)

        {
            //int number;
            //Console.Write("Enter a number: ");
            //number = Convert.ToInt32(Console.ReadLine());

            //    if (number % 2 == 0)
            //    {
            //        Console.WriteLine("number is an even number.");
            //    }
            //    else
            //    {
            //        Console.WriteLine("number is an odd number.");
            //    }
            //}
            //    }
            //}


            //using ternary
            int number = 10;
            string result = number > 5 ? "yes" : "no"; //We return as string that yes or no so take string
            Console.WriteLine(result);
        }
    }
}