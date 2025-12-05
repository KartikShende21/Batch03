using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delatefilleexample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("file deleate program");
            File.Delete("C:\\Users\\Pooja\\Desktop\\kartik\\kartik.txt");
            Console.WriteLine("File deleate");
            Console.ReadLine();
        }
    }
}
