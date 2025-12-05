using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stack_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Stack<string> stack = new Stack<string>();
            stack.Push("1st rank");
            stack.Push("2nd rank");
            stack.Push("3rd rank");

            foreach (var item in stack)
            {
                Console.WriteLine("rank position :" + item);
            }
            Console.ReadLine();
        }
    }
}
