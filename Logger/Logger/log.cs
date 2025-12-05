using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Security.Cryptography.X509Certificates;

namespace Logger
{
    public   class log
    {
        public static bool CheckExist(string foldepath)
        {
            if (!Directory.Exists(foldepath))
            {
                return false;
            }
            else
            
                return true;
        }
        public static void INFO(string msg)
        {
            if (CheckExist(msg))
            {
                Console.WriteLine(msg);
            }

        }
        public static void Debug(string msg)
        {
            if (CheckExist(msg))
            {
                Console.WriteLine(msg);
            }
        }
        public static void ERROR(string msg)
        {

            if (CheckExist(msg))
            {
                Console.WriteLine(msg);
            }
        }



        
    }
}
