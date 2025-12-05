using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;


namespace DeleteFileExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(" File Example");
            string filePath = "C:\\FileExample\\first file.txt";
            if (File.Exists(filePath))
            {
                string fileContent = File.ReadAllText(filePath);
                Console.WriteLine(fileContent);

                string sourceFilePath = "C:\\FileExample\\first file.txt";
                string destinationFilePath = "C:\\FileExample\\first file1.txt";

                File.Copy(sourceFilePath, destinationFilePath);


            }

            DateTime dt =File.GetCreationTime(filePath);

            

           
           
            Console.ReadLine();
        }
    }
}
