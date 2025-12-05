using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiInheritance
{
    public class Parents : GrandParaents
    {
        public Parents()
        {
            Console.WriteLine("PArents Constructor");
        }
        public string Name1 { get; set; }

        public string Age1 { get; set; }
    }
}
