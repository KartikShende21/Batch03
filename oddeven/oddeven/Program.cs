using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oddeven
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the no");

            int num=Convert.ToInt32(Console.ReadLine());
            if (num %2 == 0)
            {
                Console.WriteLine("Given no" + num + "is even");
            }
            else
            {
                Console.WriteLine("Number is" + num + "is odd");
            }

        }
    }
}
