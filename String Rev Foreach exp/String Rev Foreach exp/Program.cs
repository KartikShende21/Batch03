using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace String_Rev_Foreach_exp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string name = "Kartik";
            string rev = "";
            Console.WriteLine("String Reversed");
             foreach(char r in name)
            {
                rev = r + rev;
            }
             Console.WriteLine("Reversed" + rev);

        }
    }
}
