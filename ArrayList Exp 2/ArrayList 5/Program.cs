using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArrayList_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ArrayList Waterbody = new ArrayList();
            Waterbody.Add("Lake");
            Waterbody.Add("Sea");
            Waterbody.Add("Ocean");

            foreach (var type in Waterbody)
            {
                Console.WriteLine("Country name is " + type);
            }
            Console.ReadLine();
        }
    }
}
