using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eventexample
{

     public delegate void MyEventhandler(string meassage);

    public  class publisher
    {
        public event MyEventhandler Myclickevent;//eventcreate

       
        public void RaseEvent(string meassage)
        {
            Myclickevent.Invoke(meassage);
        }


    }
}
