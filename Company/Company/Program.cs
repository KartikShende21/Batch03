using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Company.CompanyDetails;

namespace Company
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Manager managerObj = new Manager();
            string value = managerObj.Access();
            Console.ReadLine();
           
        }
    }
}
