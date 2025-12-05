using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace list
{
    internal class Program
    {
        private static object employeeloyeelist;

        static void Main(string[] args)
        {
            Employee3 employee = new Employee3();
            employee.Name = "kartik1";
            employee.salary = 10;
            employee.Email = "@Test";

            Employee3 employee2 = new Employee3();  
            employee2.salary = 100;
            employee2.Email = "@mail";
            employee2.Name = "kartik2";

            List<Employee3> employeelist = new List<Employee3>();
            employeelist.Add(employee);
            employeelist.Add(employee2);


            foreach (var e in employeelist)
            {
               Console.WriteLine(e.Name);
                Console.WriteLine(e.salary);
                Console.WriteLine(e.Email);
            }
            Console.ReadLine();

        }
    }
}
