using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SealedClass
{
    public class Employee : AcoountInformation
    {
        public Employee()
        {
            Console.WriteLine("Employee Class");
        }
        public string Name { get; set; }
    }
}
