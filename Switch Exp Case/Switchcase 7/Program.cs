using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Switchcase_7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Switch case example");
            int weekvalue = Convert.ToInt32(Console.ReadLine());

            switch (weekvalue)
            {
                case 1:
                    Console.WriteLine(" SSC");
                    break;
                case 2:
                    Console.WriteLine("hsc");
                    break;
                case 3:
                    Console.WriteLine("dIPLOMA");
                    break;
                case 4:
                    Console.WriteLine("Degree");
                    break;
                

                    Console.WriteLine("Ternary example");
                    int number = Convert.ToInt32(Console.ReadLine());
                    string result = number > 10 ? "True" : "False";
                    Console.WriteLine(result);
                    Console.ReadLine();
            }
    }
}
