using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arthmetic_oprators
{
    internal class Program
    {
        static void Main(string[] args)
        {

                int result;
                int x = 10, y = 5;

                // Addition
                result = (x + y);
                Console.WriteLine("Addition : " + result);

                // Subtraction
                result = (x - y);
                Console.WriteLine("Subtraction : " + result);

                // Multiplication
                result = (x * y);
                Console.WriteLine("Multiplication : " + result);

                // Division
                result = (x / y);
                Console.WriteLine("Division : " + result);

                // Modulo
                result = (x % y);
                Console.WriteLine("Modulo: " + result);
            }
        }
    }


