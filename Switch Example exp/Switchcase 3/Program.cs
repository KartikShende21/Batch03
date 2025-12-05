using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Switchcase_3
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
                    Console.WriteLine("Summer");
                    break;
                case 2:
                    Console.WriteLine("Winter");
                    break;
                case 3:
                    Console.WriteLine("Rainy");
                    break;
                

                    Console.WriteLine("Ternary example");
                    int number = Convert.ToInt32(Console.ReadLine());
                    string result = number > 10 ? "True" : "False";
                    Console.WriteLine(result);
                    Console.ReadLine();
            }
    }
}
