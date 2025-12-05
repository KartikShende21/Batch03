using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollectionExp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> obj = new List<string>();
            obj.Add("Rohit");
            obj.Add("Anirudhha");
            obj.Add("Sejal");
            obj.Add("Aditi");
            obj.Add("Shreya");
            foreach(var i in obj)
            {
                Console.WriteLine(i);
            }
        }
    }
}
