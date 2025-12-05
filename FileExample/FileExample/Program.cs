using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace FileExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("File create Example");
            File.Create("C:\\Users\\Pooja\\source\\repos\\FileExample\\first file.txt");
            Console.WriteLine("File Created");
            Console.ReadLine();

        }
    }
}
