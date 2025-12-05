using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Conditional_Statement_Exp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num;
            Console.WriteLine("Even Or Odd");
            Console.WriteLine("Enter a Number = ");
            num = Convert.ToInt32(Console.ReadLine());

            if(num %2 !=0 )
            {
                Console.WriteLine("The Number is Odd");
            }
            else
            {
                Console.WriteLine("The Number is Even");
            }
            Console.ReadLine();

        }
    }
}
