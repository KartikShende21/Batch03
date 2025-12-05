using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using Logger;

namespace Filemanegmentlog
{
    public class Program
    {
        public static object Logg { get; private set; }

        static void Main(string[] args)
        {
            string Folderpath = "D:\\Rohit";
            Logg.INFO("INFO message");
            Logg.ERROR("Debug message");
            Logg.Debug("Error message");


        }
        //static void Log(string level, string message)
        //{
        //    try
        //    {
        //        // Prepare the log message with timestamp and log level
        //        string logMessage = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} [{level}] - {message}";

        //        // Write the log message to the file
        //        Logg.Date(logg, logMessage);
        //        //Console.WriteLine(logMessage); 
        //    }
    }
}