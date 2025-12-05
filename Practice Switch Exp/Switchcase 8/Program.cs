using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Switchcase_8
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
                    Console.WriteLine("Sea");
                    break;
                case 2:
                    Console.WriteLine("Ocean");
                    break;
                case 3:
                    Console.WriteLine("Lake");
                    break;
                case 4:
                    Console.WriteLine("Pond");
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
