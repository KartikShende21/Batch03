using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiInheritance
{
    public class GrandParaents
    {
        public GrandParaents()
        {
            Console.WriteLine("Constructor Called");
        }
        public string Name { get; set; }
        
        public string Age { get; set; }
      
    }
}
