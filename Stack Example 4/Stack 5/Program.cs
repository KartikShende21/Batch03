using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stack_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Stack<string> stack = new Stack<string>();
            stack.Push("4 wheeler");
            stack.Push("3 wheeler");
            stack.Push("2 wheeler");

            foreach (var item in stack)
            {
                Console.WriteLine("Position according to wheels :" + item);
            }
            Console.ReadLine();
        }
    }
}
