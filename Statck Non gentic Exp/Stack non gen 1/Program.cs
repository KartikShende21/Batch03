using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stack_non_gen_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Country generaic stack example");
            Stack Countries = new Stack();
            Countries.Push("Country");
            Countries.Push("State");
            Countries.Push("District");
            Countries.Push(4);

            if (Countries.Count > 0)
            {
                foreach (var country in Countries)
                {
                    Console.WriteLine(country);
                }
            }
        }
    }
}
