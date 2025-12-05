using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwitchCase
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Switch Case Example");
            int week = Convert.ToInt32(Console.ReadLine());
            switch (week)
            {
                case 1:
                    Console.WriteLine("Monday");
                    break;

                case 2:

                    Console.WriteLine("Tuesday");
                    break;
                case 3:
                    Console.WriteLine("Wednesday");
                    break;
                case 4:
                    Console.WriteLine("Thursday");
                    break;
                case 5:
                    Console.WriteLine("Friday");
                    break;
                case 6:
                    Console.WriteLine("Saturday");
                    break;
                case 7:
                    Console.WriteLine("Sunday");
                    break;
                default:
                    Console.WriteLine("Input Value");
                    break;

            }
            Console.WriteLine("Ternary Example");
            Console.WriteLine("Enter a Number = ");
            int num = Convert.ToInt32(Console.ReadLine());
            string result = num > 5 ? "Yes" : "No";
            Console.WriteLine(result);
            Console.ReadLine();
        }
    }
}
