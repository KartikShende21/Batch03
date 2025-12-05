using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SealedClass
{
    public class AcoountInformation
    {
        public AcoountInformation()
        {
            Console.WriteLine("Account Information");
        }
        public string AccountNumber { get; set; }   
        public string Password { get; set; }
    }
}
