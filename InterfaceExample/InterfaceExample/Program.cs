using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace InterfaceExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Car carObj = new Car();
            //Bike bikeObj = new Bike();

            carObj.GetDetails();
            Console.WriteLine();

            //bikeObj.GetDetails();
        }
    }
}
