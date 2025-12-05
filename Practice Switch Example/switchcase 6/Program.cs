using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace switchcase_6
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
                    Console.WriteLine("State");
                    break;
                case 2:
                    Console.WriteLine("Union territory");
                    break;
                case 3:
                    Console.WriteLine("Country");
                    break;
                case 4:
                    Console.WriteLine("Continent");
                    break;
                case 5:
                    Console.WriteLine("District");
                    break;
                case 6:
                    Console.WriteLine("Capital");
                    break;
                case 7:
                    Console.WriteLine("Tehsil");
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
