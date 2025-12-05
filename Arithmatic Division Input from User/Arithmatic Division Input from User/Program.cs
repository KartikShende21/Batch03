using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arithmatic_Division_Input_from_User
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Division of Two Integers");
            Console.WriteLine("Enter First Number = ");
            int firstnum = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter Second Number");
            int secondnum = Convert.ToInt32(Console.ReadLine());
            int result = firstnum / secondnum;
            Console.WriteLine("Division =" + result);
        }
    }
}
