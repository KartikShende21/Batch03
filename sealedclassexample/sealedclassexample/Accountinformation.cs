using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sealedclassexample
{
    internal class Accountinformation
    {
        public Accountinformation() 
        {
            Console.WriteLine("Account information class");
        }
        public string Account { get; set; }
        public string password { get; set; }
    }
}
