using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Conditional_Statement_using_Nested
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int year;
            Console.WriteLine("Leap Year");
            Console.WriteLine("Enter a Year");
            year = Convert.ToInt32(Console.ReadLine());

            if (year % 4 ==0)
            {
                if(year % 100 == 0)
                {
                    if(year % 400 ==0)
                    {
                        Console.WriteLine("The Year is a Leap Year");
                    }
                    else
                    {
                        Console.WriteLine("Not Leap Year");
                    }
                }
            }


        }
    }
}
