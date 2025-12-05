using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Opps
{
    internal class Employee
    {
        public Employee()
        {
            Console.WriteLine("Constructor is called");
        }
        public Employee(string message)
        {
            Console.WriteLine(message);
        }
        public void Message(string message)
        {
            Console.WriteLine(message);
        }
        public void Message()
        {
            Console.WriteLine("MessAGe");
        }

    }
}
