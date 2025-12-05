using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StackNonGen
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Non generaic stack example");
            Stack Countries = new Stack();
            Countries.Push("IND");
            Countries.Push( "USA");
            Countries.Push( "UK");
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
