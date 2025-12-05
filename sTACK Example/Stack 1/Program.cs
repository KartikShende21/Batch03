using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stack_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Stack<string> stack = new Stack<string>();
            stack.Push("Space");
            stack.Push("sky");
            stack.Push("Land");

            foreach (var item in stack)
            {
                Console.WriteLine("position :" + item);
            }
            Console.ReadLine();
        }
    }
}
