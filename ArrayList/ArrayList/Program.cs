using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArrayListExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ArrayList Countries = new ArrayList();
            Countries.Add("India");
            Countries.Add("UK");
            Countries.Add("USA");

            foreach (var Country in Countries)
            {
                Console.WriteLine("Country name is " +Country);
            }
            Console.ReadLine();
        }
    }
}
