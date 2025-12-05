using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Table_of_2_using_loop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num =2;
            int last = 10;
            Console.WriteLine("Table of 2");
            for (int i = 1; i <= last; i++)
            {
                Console.WriteLine($"{num}x {i} = {num*i}");
            }


        }
    }
}
