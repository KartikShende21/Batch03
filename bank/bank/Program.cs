using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bankdeatails;

namespace bank
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Carddetails obj = new Carddetails(); // we cancnot access it outside project cz it is in internal class.
           // obj.balance();
            roomservice roomseriveobj = new roomservice();
            Console.WriteLine(roomseriveobj.services());
            Console.WriteLine(roomseriveobj.paintaingservice());
        }
    }
}
