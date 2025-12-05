using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace getfiless
{
    internal class Program
    {
        static void Main(string[] args)
        {
            String FolderPath = "D:\\kyc";
            string[] filedeatils = Directory.GetFiles(FolderPath);
            Console.WriteLine("total files" + filedeatils.Count());
            foreach (string file in filedeatils)
            {
                Console.WriteLine(file);

            }
            Console.WriteLine("derive example");
            string Drivename = "D:\\";


            DriveInfo[] obj = DriveInfo.GetDrives();

            foreach (var items in obj)
            {
                Console.WriteLine(items);

            }
            string[] foldrDetails = Directory.GetDirectories(Drivename);

            foreach (var item in foldrDetails)
            {
                Console.WriteLine(item);
            }



            string filepath = "C:\\kyc";
            using (StreamWriter sw = new StreamWriter(filepath))
            {
                sw.WriteLine("this is c#");
            }
               
            
        }
    }
}
