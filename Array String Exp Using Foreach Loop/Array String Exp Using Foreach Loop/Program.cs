using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Array_String_Exp_Using_Foreach_Loop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] cars = { "BMW", "Ferrari", "Fortuner", "Scorpio", "Porsche" };
            Console.WriteLine("Printing the String");

            foreach (string car in cars)
            {
                Console.WriteLine(car);
            }
            Console.ReadLine();
        }
    }
}
