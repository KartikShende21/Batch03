using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreateFileExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("File create example");
            string filePath = "C:\\Users\\Pooja\\Desktop\\kartik\\kartiks\\dotnet1.txt";
            //File.Create(filePath);

            //Console.WriteLine("file created");
            //string content = File.ReadAllText(filePath);
            string[] name=File.ReadAllLines(filePath);
            Console.WriteLine(filePath);
            //File.WriteAllText(filePath, content);
            if (File.Exists(filePath))
            {
                string filecontent = File.ReadAllText(filePath);
                Console.WriteLine(filecontent);
                File.Copy(filePath, filecontent);
            }
            FileAttributes attr
                = File.GetAttributes(filePath);

            Console.ReadLine();
        }
    }
}
