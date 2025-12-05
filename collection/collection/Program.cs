using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace collection
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> NameObj = new List<string>();
            NameObj.Add("Kartik");
            NameObj.Add("Adhyan");
            NameObj.Add("Rohit");
            NameObj.Add("Trupti");

            foreach (var i in NameObj)
            {
                Console.WriteLine(i);
            }
        }
    }
}
