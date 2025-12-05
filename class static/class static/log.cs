using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace class_static
{
    public static class log
    {
        public static void info(string meassage)
        {
            Console.WriteLine(meassage);
        }
        public  static void debug(string meassage)
        {
            Console.WriteLine(meassage);
        }
        public static  void error(string meassage)
        {
            Console.WriteLine(meassage);
        }
    }
}//here we crete function static but not class static 
