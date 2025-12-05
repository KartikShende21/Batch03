using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace singleton
{
    public class singleton2
    {
       private employee()
        {
            Console.WriteLine("Employee");
        }
        public static void GetMassage()
        {
            Console.WriteLine("hello");
        }
    }
}
