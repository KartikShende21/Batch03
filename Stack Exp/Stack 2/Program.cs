using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stack_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Stack<string> stack = new Stack<string>();
            stack.Push("1st floor");
            stack.Push("2nd floor");
            stack.Push("3rd floor");

            foreach (var item in stack)
            {
                Console.WriteLine("floor position :" + item);
            }
            Console.ReadLine();
        }
    }
}
