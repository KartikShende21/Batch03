using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CopConstructor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee employeeObj1 = new Employee();
            Employee employeeObj2 = new Employee(employeeObj1);
            Console.WriteLine(employeeObj2.Age);
            Employee employeeObj3 = new Employee(employeeObj2);
            Console.WriteLine(employeeObj3.Age);
            Employees emp = new Employees();
            Console.WriteLine(emp.name);
            Console.WriteLine();
        }
    }
}
