using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eventexample
{
    public  class subsriber
    {

        public void receivemeassage(string meassage)
        {
            Console.WriteLine("event meassage:" + meassage);
        }

    }
}
