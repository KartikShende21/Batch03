using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace advance_c_sharp
{
    internal class Program
    {
        private static IEnumerable<string> names;

        static void Main(string[] args)
        {
            List<string> names = new List<string>();
            names.Add("kartik");
            names.Add("Adhyan");
            names.Add("Trupti");

            foreach (var name in names)
            {
                Console.WriteLine(name);
            }
            Console.ReadLine();
        }
    }
}
-