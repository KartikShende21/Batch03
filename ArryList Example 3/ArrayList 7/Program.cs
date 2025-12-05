using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArrayList_7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ArrayList College = new ArrayList();
            College.Add("Students");
            College.Add("Proffessors");
            College.Add("Clerk");

            foreach (var type in College)
            {
                Console.WriteLine(" name is " + type);
            }
            Console.ReadLine();
        }
    }
}
