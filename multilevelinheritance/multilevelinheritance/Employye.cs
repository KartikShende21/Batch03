using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace multilevelinheritance
{
    internal class Employye : company
    {
        public Employye() 
        {
            Console.WriteLine("Employee");
        }
        public string Employee { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

    }
}
