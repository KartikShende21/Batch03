using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SortedListt_non_gen._
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SortedList Countries = new SortedList();
            Countries.Add(1, "IND");
            Countries.Add(2, "USA");
            Countries.Add(3, "UK");

            if (Countries.Count > 0)
            {
                foreach (DictionaryEntry country in Countries)
                {
                    Console.WriteLine(country.Key +" "+ country.Value );
                }
            }
        }
    }
}
