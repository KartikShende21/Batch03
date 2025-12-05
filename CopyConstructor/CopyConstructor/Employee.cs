using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CopyConstructor
{
    public class Employee
    {
        public Employee()
        {
            Console.WriteLine("Contructor");
        }
        public Employee(Employee emp)
        {
            Console.WriteLine("Rohit Copy Constructor");
        }
        public void GetMessage()
        {
            Console.WriteLine("Rohit");
        }
    }
}
