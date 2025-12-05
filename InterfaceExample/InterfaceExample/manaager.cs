using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace interfaceexample
{
    public class manaager : IEmployee, ICompnay
    {
        public void Message()
    {
            Console.WriteLine("meassage");
    }
    public void compnaydetails()
    {
            Console.WriteLine("ede");
    }

}
}

