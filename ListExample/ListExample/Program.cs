using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace listexample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee employee = new Employee();
            employee.name = "pornima";
            employee.email = "kklk";
            employee.salary = 40000;

            Employee employee1= new Employee();
            employee1.name = "mansi";
            employee1.email = "kkkkj";
            employee1.salary = 54000;

            List<Employee> employeelist = new List<Employee>();
            employeelist.Add(employee);
            employeelist.Add(employee1);
            if (employeelist.Count > 0)
            {
                foreach (var empobj in employeelist)
                {
                    Console.WriteLine(empobj.name);
                    Console.WriteLine(empobj.email);
                    Console.WriteLine(empobj.salary);

                }
            }
            Console.WriteLine("Total count is :" +employeelist.Count);



        }
    }
}
