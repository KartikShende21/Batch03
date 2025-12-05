using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Dataread
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter first number");
            int firstNumber = Convert.ToInt16(Console.ReadLine());
            Console.WriteLine("Enter Second number");
            int SecondNumber = Convert.ToInt16(Console.ReadLine());

            int result = firstNumber + SecondNumber;
            Console.WriteLine("Result =" + result);

          

            int a = 5;
            int n = 34;
            int c = a + n;
            Console.WriteLine("C=" + c);

        }
    }
}

