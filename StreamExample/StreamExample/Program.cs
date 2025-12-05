using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StreamExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            string filePath = "C:\\KYC\\tets.txt";
            StreamWriter sw = new StreamWriter(filePath);
            sw.WriteLine("This is ");
        }
    }
}
