using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArrayList_9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ArrayList Pen = new ArrayList();
            Pen.Add("Ball pen");
            Pen.Add("Gel pen");
            Pen.Add("Ink pen");
            


            foreach (var Pentype in Pen)
            {
                Console.WriteLine("Continent name is " + Pentype);
            }
            Console.ReadLine();
        }
    }
}
