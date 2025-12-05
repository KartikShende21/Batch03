using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArrayList_8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ArrayList HomeAppliance = new ArrayList();
            HomeAppliance.Add("TV");
            HomeAppliance.Add("Fridge");
            HomeAppliance.Add("Washing Machine");
            HomeAppliance.Add("Home Theatre");
            HomeAppliance.Add("Laptop");
            HomeAppliance.Add("Vaccume cleaner");


            foreach (var type in HomeAppliance)
            {
                Console.WriteLine("Appliance name is " + type);
            }
            Console.ReadLine();
        }
    }
}
