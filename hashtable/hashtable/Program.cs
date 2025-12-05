using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections;

namespace hashtable
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Hashtable countries = new Hashtable();
            countries.Add("ind", "india");
            countries.Add("uk", "united k");
            countries.Add("us", "united state");

            Console.WriteLine("reading element from hashtable")
            if (countries.Count > 0)
            {
                foreach (DictionaryEntry country in countries)
                {
                    Console.WriteLine(country.Key + " " + country.Value);

                }
            }
        }
    }
}
