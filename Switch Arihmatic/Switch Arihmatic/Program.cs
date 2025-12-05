using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Switch_Arihmatic
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Arithmatic : ");
            int num = Convert.ToInt32(Console.ReadLine());

            switch (num)
            {

                case 1:
                    Console.WriteLine("Addition of Two Numbers");
                    Console.WriteLine("Enter first number: ");
                    int firstNumber = Convert.ToInt32(Console.ReadLine());

                    Console.WriteLine("Enter second number: ");
                    int secondNumber = Convert.ToInt32(Console.ReadLine());

                    Console.WriteLine("Addition of " + firstNumber + " and " + secondNumber + " is " + (firstNumber + secondNumber));
                    break;

                case 2:
                    Console.WriteLine("Substraction of Two Numbers");
                    Console.WriteLine("Enter first number: ");
                    int Number1 = Convert.ToInt32(Console.ReadLine());

                    Console.WriteLine("Enter second number: ");
                    int Number2 = Convert.ToInt32(Console.ReadLine());

                    Console.WriteLine("Substraction of " + Number1 + " and " + Number2 + " is " + (Number1 - Number2));
                    break;

                case 3:
                    Console.WriteLine("Multiplication of Two Numbers");
                    Console.WriteLine("Enter first number: ");
                    int num1 = Convert.ToInt32(Console.ReadLine());

                    Console.WriteLine("Enter second number: ");
                    int num2 = Convert.ToInt32(Console.ReadLine());

                    Console.WriteLine("Multipliction of " + num1 + " and " + num2 + " is " + (num1 * num2));
                    break;

                case 4:
                    Console.WriteLine("Division of Two Numbers");
                    Console.WriteLine("Enter first number: ");
                    int firstnum1 = Convert.ToInt32(Console.ReadLine());

                    Console.WriteLine("Enter second number: ");
                    int secondnum2 = Convert.ToInt32(Console.ReadLine());

                    Console.WriteLine("Addition of " + firstnum1 + " and " + secondnum2 + " is " + (firstnum1 / secondnum2));
                    break;

                default:
                    Console.WriteLine("Input correct day of the week");
                    break;
            }



        }
    }
}
        