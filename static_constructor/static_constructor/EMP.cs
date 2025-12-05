using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace static_constructor
{
    class EMP
    {
        public EMP()
        {
            Console.WriteLine("hello copy");
        }
        public EMP(EMP eMP)
        {
            Console.WriteLine("hello copy constructor");
        }
       
    }
}
