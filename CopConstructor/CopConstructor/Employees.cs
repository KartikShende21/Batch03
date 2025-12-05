using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CopConstructor
{
    internal class Employees
    {
        public string name {  get; set; }
        public Employees()
        {
            name = "Kartik";
        }
        public Employees(Employees e)
        {
            name = e.name;
        }

    }
}
