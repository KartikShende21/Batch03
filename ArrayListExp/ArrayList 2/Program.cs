using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArrayList_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            {
                ArrayList Continent = new ArrayList();
                Continent.Add("Antartica");
                Continent.Add("Africa");
                Continent.Add("North america");
                Continent.Add("South america");
                Continent.Add("Europe");
                Continent.Add("Asia");


                foreach (var Country in Continent)
                {
                    Console.WriteLine("Continent name is " + Country);
                }
                Console.ReadLine();
            }
        }
    }
}
