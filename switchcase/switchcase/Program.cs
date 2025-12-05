
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace switchcase
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("switch case example");
            int weekvalue = Convert.ToInt32(Console.ReadLine());

            switch (weekvalue)

            {
                case 1:
                    Console.WriteLine("monday");
                    break;
                case 2:
                    Console.WriteLine("tuseday");
                    break;
                case 3:
                    Console.WriteLine("wensday");
                    break;
                case 4:
                    Console.WriteLine("tue");
                    break;
                case 5:
                    Console.WriteLine("fri");
                    break;
                case 6:
                    Console.WriteLine("saturday");
                    break;
                case 7:
                    Console.WriteLine("sunday");
                    break;

            }


        }
    }
}
