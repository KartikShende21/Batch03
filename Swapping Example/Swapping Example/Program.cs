using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Swapping_Example
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter the first number: ");
            int num1 = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter the second number: ");
            int num2 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine($"Before Swapping: num1 = {num1}, num2 = {num2}");

            
            int temp = num1;
            num1 = num2;
            num2 = temp;

            Console.WriteLine($"After Swapping: num1 = {num1}, num2 = {num2}");
        }
    }
}
    

