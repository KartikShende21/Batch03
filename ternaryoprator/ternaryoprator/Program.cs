using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ternaryoprator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ternary example");
            int number = Convert.ToInt32(Console.ReadLine());
            string result = (number > 5 ? "YES" : "NO");
            Console.WriteLine(result);
            Console.ReadLine();

            for (int i = 1; i < number; i++)
            {
                if (i == 5)
                {
                    continue;
                }
                if (i == 7)
                {
                    break;
                }
                Console.WriteLine(i);
            }
                Console.ReadLine();
            

        }
    }
}
