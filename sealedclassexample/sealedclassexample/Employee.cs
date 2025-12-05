using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SealedClassExample
{
    internal class Employee : AccountInformation
    {
        public Employee() 
        {
            Console.WriteLine("Employee class");
        }
        public string Name { get; set; }    
    }
}
