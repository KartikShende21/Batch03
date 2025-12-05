using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Class_Example_Access_Modifier
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CardDetails cardDetails = new CardDetails();

            Console.WriteLine(cardDetails.GetATMPin());

            Console.WriteLine(cardDetails.Balance());

        }
    }
}
