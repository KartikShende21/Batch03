using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Division
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("ENTER the first number");
            int firstno = Convert.ToInt16(Console.ReadLine());
            Console.WriteLine("second no");
            int secondno = Convert.ToInt16(Console.ReadLine());

            //int result = firstno + secondno;
            //int result1 = firstno - secondno;
            //int result2 = firstno * secondno;
            //Console.WriteLine("addition result :" + result);
            //Console.WriteLine("substraction result :" + result1);
            //Console.WriteLine("multiple result :" + result2);
            int result3 = firstno / secondno;
            Console.WriteLine("Division result :" + result3);
            Console.ReadLine();
        }
    }
}
