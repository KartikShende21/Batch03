using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FibonaciiExp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter the number of  Fibonacci Series");
            int n = Convert.ToInt32(Console.ReadLine());

            int first = 0, second = 1;

            Console.WriteLine("\nFibonacci sequence:");
            for (int i = 0; i < n; i++)
            {
                Console.Write(first + " ");
                int next = first + second;
                first = second;
                second = next;
            }

        }
    }
}
    

