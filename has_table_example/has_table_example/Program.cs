using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace has_table_example
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hash Table Example");
            Console.ReadLine();

            Console.WriteLine("Additiong element into table");
            Hashtable ht = new Hashtable();
            ht.Add("India","IND");
            ht.Add("America", "US");
            ht.Add("Africa", "SHRI LANKA");
            Console.WriteLine("Reading Element from table");
            if (ht.Count > 0 )
            {
                foreach (DictionaryEntry ht2 in ht)
                {
                    Console.WriteLine(ht2.Key+" "+ht2.Value);
                }
                Console.ReadLine();
            }

        }
    }
}
