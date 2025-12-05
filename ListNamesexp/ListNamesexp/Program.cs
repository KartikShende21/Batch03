using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ListNamesexp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> Cars = new List<string>();

            
            Cars.Add("Audi");
            Cars.Add("Ferrari");
            Cars.Add("Bolero");
            Cars.Add("Mercedes");
            Cars.Add("Fortuner");

            
            Console.WriteLine("List of Cars:");
            foreach (string car in Cars)
            {
                Console.WriteLine(car);
            }

        }
    }
}
