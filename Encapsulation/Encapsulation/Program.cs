using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Encapsulation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee employee = new Employee();
            employee.EmpName = "Rohit";
            employee.EmpEmail = "rohitp@gmail.com";
            employee.EmpMobile = 2345;
            employee.CreatedOn = DateTime.Now;
            employee.CreatedBy = 1;
            employee.ModifyOn = DateTime.UtcNow;
            employee.ModifyBy = 1;
            GetEmployeeData();
            Console.ReadLine();

        }
        public static void GetEmployeeData()
        {
            Employee employee = new Employee();

            employee.EmpName = "Rohit";
            employee.EmpEmail = "rohitpatilgmail.com";
            employee.EmpMobile = 1245 ;


            Console.WriteLine("Employee Name =" + employee.EmpName);
            Console.WriteLine("Employee Email =" + employee.EmpMobile);
            Console.WriteLine("Employee Mobile =" + employee.EmpMobile);
        }
    }
}
