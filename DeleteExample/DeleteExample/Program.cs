using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeleteExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Delete Example");
            File.Delete("C:\\FileExample.txt");
            Console.WriteLine("File Deleted");
            Console.ReadLine();
        }
    }
}
