
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eventexample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            publisher publisherobj= new publisher();
            subsriber subsriberobj1 = new subsriber();

            MyEventhandler delobj = publisherobj.RaseEvent;//assign raiseevent to delegate publsiher ka event
            delobj += subsriberobj1.receivemeassage;//funtion ko assign to dlegate
            delobj -= subsriberobj1.receivemeassage;

            delobj("event triggered ");
            Console.ReadLine();



        }
    }
}
