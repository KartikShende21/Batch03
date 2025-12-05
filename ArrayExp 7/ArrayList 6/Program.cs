using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArrayList_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ArrayList StudentName = new ArrayList();
            StudentName.Add("Hrushikesh");
            StudentName.Add("Ankit");
            StudentName.Add("Vishal");

            foreach (var name in StudentName)
            {
                Console.WriteLine("Country name is " + name);
            }
            Console.ReadLine();
        }
    }
}
