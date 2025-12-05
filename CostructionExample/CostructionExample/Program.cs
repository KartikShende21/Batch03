using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CostructionExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
                Employee employee = new Employee();

                Console.WriteLine(employee.Message("Kartik", 25, "Old"));

                Console.WriteLine(employee.Message("Kartik", "New"));
            
        }
    }
}
