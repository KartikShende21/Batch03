using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace construtoreaxmple
{
    public static  class Employee
    {
        static Employee(string msg)//in static class we cant access parametrized constuctor it gives error
        {
            Console.WriteLine("hjgjg");
        }
        static  Employee()//here we cant access private constrctor when we sue static then we can call constructor 
        {
            Console.WriteLine("constructor");

        }
        public static void meassage()
        {
            Console.WriteLine("hello");
        }
    }
}
