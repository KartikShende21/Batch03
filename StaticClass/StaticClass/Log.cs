using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StaticClass
{
    public static class Log
    {
        public static void Debug(string message)
        {
            Console.WriteLine(message);
        }

        public static int Error(int err)
        {
            return err;
        }

    }

}