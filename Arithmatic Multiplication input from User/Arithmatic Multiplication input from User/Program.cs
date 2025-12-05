using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arithmatic_Multiplication_input_from_User
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Multiplication of Two Integers");
            Console.WriteLine("Enter First Number = ");
            int num = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter Second Number");
            int num2 = Convert.ToInt32(Console.ReadLine());
            int result = num * num2;
            Console.WriteLine("Multiplication =" + result);
        }
    }
}
