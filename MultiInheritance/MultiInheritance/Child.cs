using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiInheritance
{
    public class Child : Parents
    {
        public Child()
        {
            Console.WriteLine("Child Constructor");
        }
        public string Name2 { get; set; }

        public string Age2 { get; set; }
    }
}
