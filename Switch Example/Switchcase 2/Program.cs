using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Switchcase_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Switch case example");
            int weekvalue = Convert.ToInt32(Console.ReadLine());

            switch (weekvalue)
            {
                case 1:
                    Console.WriteLine("Morning");
                    break;
                case 2:
                    Console.WriteLine("Afternoon");
                    break;
                case 3:
                    Console.WriteLine("Night");
                    break;
                default:
                    Console.WriteLine("Number is not selected");
                    break;

                    Console.WriteLine("Ternary example");
                    int number = Convert.ToInt32(Console.ReadLine());
                    string result = number > 10 ? "True" : "False";
                    Console.WriteLine(result);
                    Console.ReadLine();
            }
        }
    }
}
