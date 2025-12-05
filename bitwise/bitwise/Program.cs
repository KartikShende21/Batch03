using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bitwise
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
                int x = 5, y = 10, result;

                // Bitwise AND Operator
                result = x & y;
                Console.WriteLine("Bitwise AND: " + result);

                // Bitwise OR Operator
                result = x | y;
                Console.WriteLine("Bitwise OR: " + result);

                // Bitwise XOR Operator
                result = x ^ y;
                Console.WriteLine("Bitwise XOR: " + result);

                // Bitwise Complement Operator
                result = ~x;
                Console.WriteLine("Bitwise Complement: " + result);

                // Bitwise LEFT SHIFT Operator
                result = x << 2;
                Console.WriteLine("Bitwise Left Shift: " + result);

                // Bitwise RIGHT SHIFT Operator
                result = x >> 2;
                Console.WriteLine("Bitwise Right Shift: " + result);

            }
        }
    }
