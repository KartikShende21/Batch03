using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POS
{
    internal class Program
    {
        static void Main(string[] args)
        {
            UserDetails userObj = new UserDetails();
            Manager manager = new Manager();
            Console.WriteLine("Manager Name" + manager.GetManager());
            Console.WriteLine("Manager Value" + manager.GetSal());
            Console.WriteLine("Employee Name" + userObj.GetEmployee());
            Console.WriteLine("Employee Salary" +userObj.GetSalary());
        }
    }
}
