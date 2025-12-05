using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArrayList_4
{
    internal class Program
    {
        static void Main(string[] args)
        {

            ArrayList Bikes = new ArrayList();
            Bikes.Add("Commuter bike");
            Bikes.Add("Adv bike");
            Bikes.Add("sports tourer bike");

            foreach (var type in Bikes)
            {
                Console.WriteLine("Country name is " + type);
            }
            Console.ReadLine();
        }
    }
}
