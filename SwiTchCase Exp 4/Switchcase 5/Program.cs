using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Switchcase_5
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
                    Console.WriteLine("Asia");
                    break;
                case 2:
                    Console.WriteLine("Africa");
                    break;
                case 3:
                    Console.WriteLine("Antartica");
                    break;
                case 4:
                    Console.WriteLine("South america");
                    break;
                case 5:
                    Console.WriteLine("North america");
                    break;
                case 6:
                    Console.WriteLine("Europe");
                    break;
                case 7:
                    Console.WriteLine("Australia");
                    break;


                    Console.WriteLine("Ternary example");
                    int number = Convert.ToInt32(Console.ReadLine());
                    string result = number > 10 ? "True" : "False";
                    Console.WriteLine(result);
                    Console.ReadLine();
            }
    }
}
