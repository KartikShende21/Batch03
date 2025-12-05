using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SumofDigitExp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a number: ");
            int number = ConvertTo32(Console.ReadLine());

            int sum = 0;

            while (number != 0)
            {
                sum += number % 10;
                number /= 10;       
            }

            Console.WriteLine($"The sum of the digits is: {sum}");
        }

        private static int ConvertTo32(string v)
        {
            throw new NotImplementedException();
        }
    }
}
    

