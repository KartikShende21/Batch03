


using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace arry_list_country
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ArrayList country = new ArrayList();
            country.Add("India");
            country.Add("America");
            country.Add("lunddon");
            country.Add("uganda");
            country.Add("Afarica");

            foreach (var i in country)
            {
                Console.WriteLine(i);
            }
            Console.ReadLine();

        }
    }
}
