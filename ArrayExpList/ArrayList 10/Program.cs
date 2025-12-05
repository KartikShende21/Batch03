using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArrayList_10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ArrayList Politics = new ArrayList();
            Politics.Add("MP");
            Politics.Add("MLA");
            Politics.Add("PRIME MINISTER");



            foreach (var type in Politics)
            {
                Console.WriteLine(" PERSON is " + type);
            }
            Console.ReadLine();
        }
    }
}
