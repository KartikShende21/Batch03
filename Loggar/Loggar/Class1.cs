using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Threading.Tasks;

namespace Loggar
{
    public class Logg
    {
        public static bool CheckExist(string Folderpath)
        {
            if (!Directory.Exists(Folderpath))
            {
                return true;
            }
             
            return false;

        }
        public static void INFO(string Message)
        {
            if (CheckExist(Message))
            {
                Console.WriteLine(Message);
            }
        }
        public static void ERROR(string Message)
        {
            if (CheckExist(Message))
            {
                Console.WriteLine(Message);
            }
        }
        public static void Debug(string Message)
        {
            if (CheckExist(Message))
            {
                Console.WriteLine(Message);
            }
        }
        public static void DateTime(string Message)
        {
            if (CheckExist(Message))
            {
                Console.WriteLine(Message);
           }


        }
       // static void Logg(string level, string message)
        //{
        //    try
        //    {
        //        
        //        string logMessage = $"{.Now:yyyy-MM-dd HH:mm:ss} [{level}] - {message}";

        //        
        //        Logg.DateTime(logMessage);
        //        Console.WriteLine(logMessage); 
        //    }
        //}

        //private static void DateTime(string logMessage)
        //{
        //    throw new NotImplementedException();
        //}
    }
}