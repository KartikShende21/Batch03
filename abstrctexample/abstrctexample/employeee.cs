using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace abstrctexample
{
    public class employeee :compnay
    {
        public override void gstdetails()//we use override to override the function of base class in derived class
        {
            Console.WriteLine("Abstrct method");
        }
    }
}
