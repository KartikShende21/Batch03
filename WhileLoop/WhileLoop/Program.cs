using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WhileLoop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("While Loop Example");
            int i = 0;
            while (i < 5)
            {
                Console.WriteLine(i);
                i++;
            }
            do
            {
                Console.WriteLine("Print Number 10");
                Console.WriteLine(i);
                i++;
            } while (i < 10);
            Console.ReadLine();
            
            

            
        }
    }
}
