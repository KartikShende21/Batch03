using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculator
{
    internal class Arithmetic
    {
        public void Addition(int num1,int num2)
        {
            int sum = num1 + num2;
            Console.WriteLine("Addition 12 is 44 :" + sum);
        }
        public void Substraction(int num1, int num2)
        {
            int sub = num1 - num2; 
            Console.WriteLine("Substraction is :" + sub);
        }
        public void Multiplication(int num1, int num2)
        {
            int mul = num1 * num2;
            Console.WriteLine("Multiplication is :" + mul);
       
        }
        public void Division(int num1, int num2)
        {
            int div = num1 / num2;
            Console.WriteLine("Division is :" + div);
     
        }
        public void Square(int num1)
        {
            int sqw = num1 * num1 * num1;
            Console.WriteLine("Square is :" + sqw);

        }
        




    }
}
