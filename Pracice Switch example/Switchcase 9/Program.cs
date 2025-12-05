using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Switchcase_9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Switch case example");
            int value = Convert.ToInt32(Console.ReadLine());

            switch (value)
            {
                case 1:
                    Console.WriteLine("Scooty");
                    break;
                case 2:
                    Console.WriteLine("Superbike");
                    break;
                case 3:
                    Console.WriteLine("Adventure bike");
                    break;
                case 4:
                    Console.WriteLine("Commuter bike");
                    break;
                case 5:
                    Console.WriteLine("Rally bike");
                    break;


                    Console.WriteLine("Ternary example");
                    int number = Convert.ToInt32(Console.ReadLine());
                    string result = number > 10 ? "True" : "False";
                    Console.WriteLine(result);
                    Console.ReadLine();
            }
        }
    }
}
