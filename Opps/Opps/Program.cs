using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Opps
{
    internal class program
    {

    

    static void Main(string[] args)
        {
        Employee employeeObj = new Employee();
            Employee employeeObj1= new Employee("Parameter");
            Console.WriteLine("Overload example");
            employeeObj.Message();
            employeeObj.Message("paramater");
            
        }
    }
}
