using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CopConstructor
{
    internal class Employee
    {
        public int Age { get; set; }
        public Employee()
        {
            Age = 25;
        }

        public Employee(Employee E)
        {
            this.Age = E.Age;
        }
        //public string Name {  get; set; }

        //public Employee(string Name)
        //{
        //    this.Name = Name;
        //}
    }
}
