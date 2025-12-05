using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employees
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee employee = new Employee();
            employee.EmpName = "adhyan";
            employee.EmpMail = "adhyan@gmail";
            employee.EmpMob = 1234;
            employee.Createdon = DateTime.Now;
            employee.Createdby = 1;
            employee.Modifiyby = 1;
            employee.Modifiyon = DateTime.UtcNow;

            Console.WriteLine("Employee Name :-" + employee.EmpName);
            Console.WriteLine("Employee Mail :-" + employee.EmpMail);
            Console.WriteLine("Employee Mobile :-" + employee.EmpMob);


            Console.ReadLine();
        }
        public static void GetEmployeeData()
        {

            Employee employee1 = new Employee();
            employee1.EmpName = "Kartik";
            employee1.EmpMail = "kartik.shende2018@gmail.com";
            employee1.EmpMob = 7387;

            Console.WriteLine("Employee Name :-" + employee1.EmpName);
            Console.WriteLine("Employee Mail :-" + employee1.EmpMail);
            Console.WriteLine("Employee Mobile :-" + employee1.EmpMob);

        }
    }
}
