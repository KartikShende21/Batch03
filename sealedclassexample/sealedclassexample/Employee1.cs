using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sealedclassexample
{
    internal class Employee1:Accountinformation
    {
        public Employee1() 
        {
            Console.WriteLine("emp class");   
        }
        public string Name { get; set; }
    }
}
