using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace abstrctexample
{
    public abstract class compnay
    {
         public void  comapnydetails()
        {
            Console.WriteLine("compsnydetail");
        }
        abstract public void gstdetails();//here we delacre the method so we use here abstract keyword otherwise giveserror  we sre not implement it just declare it so we use abstrct keyword

    }
}
