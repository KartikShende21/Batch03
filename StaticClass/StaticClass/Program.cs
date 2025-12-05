using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StaticClass
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Static Example");
            Log.Debug("Start GetEmployee Function");
            Console.WriteLine("Employee Name" + Employee.GetEmployee());
            Log.Debug("End GetEmployee Function");

            Log.Debug("Start Get Payrol Details Function");
            Console.WriteLine("Employee Salary" + Employee.PayrolDetails());
            Log.Debug("End Get Payrol Details Function");
            Console.ReadLine();
                    
        }
    }
}
