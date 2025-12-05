using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Partial_Class_Example
{
    internal class Program
    {
        static void Main(string[] args)
        {

            UserDetails userObj = new UserDetails();
            Console.WriteLine("Employee Name" + " " + userObj.GetEmployee());
            Console.WriteLine("Employee Salary" + " " + userObj.GetSalary());
            Console.WriteLine("Employee Bill" +" "+ userObj.GetBillings());
        }
    }
}
