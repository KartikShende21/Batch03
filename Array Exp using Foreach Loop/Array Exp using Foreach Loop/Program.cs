using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Array_Exp_using_Foreach_Loop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] num = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            Console.WriteLine("Defing Array using For Loop");

            foreach(int i in num)
            {
                Console.WriteLine("Number =" + num);
                Console.ReadLine();
            }
        }
    }
}
