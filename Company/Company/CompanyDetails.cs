using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company
{
    public class CompanyDetails
    {
        protected string GetMessage()
        {
            return "FB0077";
        }
        public string GetDetail()
        {
            Console.WriteLine(GetMessage());
            return "fdfd";
        }
        
        public class Manager : CompanyDetails
        {
            public string Access()
            {
                GetMessage();
                return "value";
            }
        }
    }
}
