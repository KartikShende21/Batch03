using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stack_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Stack<string> stack = new Stack<string>();
            stack.Push("MP");
            stack.Push("MLA");
            stack.Push("Prime Minister");

            foreach (var item in stack)
            {
                Console.WriteLine(" position :" + item);
            }
            Console.ReadLine();
        }
    }
}
