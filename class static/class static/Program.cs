using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace class_static
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("static class example");
            log.debug("start GetEmployee function");

            Console.WriteLine("Employee name is:  " + Employee.GetEmployee());//we are using static so we are calling function by using class anme
            log.debug("end GetEmployee function");

            log.debug("start payrools function");
            Console.WriteLine("Employee salary is: " + Employee.payrools());
            log.debug("end payrools function");
            Console.ReadLine();

            Manager.GetMessage();
            //Manager managerobj = new Manager();
            //managerobj.GetMessage();
            Console.ReadLine();

        }
    }
}
