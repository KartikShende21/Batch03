using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace String
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("String");
            string rev = Console.ReadLine();
            Console.WriteLine("Reversed String");

            for (int i = rev.Length - 1; i >= 0; i--)
            {
                Console.Write(rev[i]);
            }
            Console.ReadLine();
        }
    }
}
            
    

