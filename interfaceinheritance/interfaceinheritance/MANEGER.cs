using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace interfaceinheritance
{
    public class MANEGER : i , k
    {
        public void Message()
        {
            Console.WriteLine("kartik");
        }
        public void companyDetail()
        {
            Console.WriteLine("soctwere company");
        }

        public void companyDetails()
        {
            throw new NotImplementedException();
        }
    }
}
