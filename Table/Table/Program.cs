using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Table
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num = 2;
            int last = 10;
            int i = 1;
            Console.WriteLine("Table of 2");
            while(i <=last)
            {
               Console.WriteLine($"{num}x {i} = {num * i}");
                i++;
            }
        }
    }
}
