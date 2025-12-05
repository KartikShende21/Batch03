using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace inputNmber
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enterv your age");
            int age =Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Your age is :" + age);  
        }
    }
}