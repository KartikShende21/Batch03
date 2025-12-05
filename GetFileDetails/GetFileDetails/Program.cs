using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GetFileDetails
{
    internal class Program
    {
        public static object DriveDetails { get; private set; }

        static void Main(string[] args)
        {
            string FolderPath = "C:\\KYC";
            string[] fileDetails = Directory.GetFiles(FolderPath);

            Console.WriteLine("Total Files" + fileDetails.Count());


            foreach (var files in fileDetails)
            {
                Console.WriteLine(files);
            }

            Console.WriteLine("Drive Example");
            string DriveName = "C:\\";
            DriveInfo[] obj = DriveInfo.GetDrives();


            foreach (var items  in obj)
            {
                string[] folders = Directory.GetDirectories(items.ToString());
                foreach(string folder in folders)
                {
                    Console.WriteLine($"{folder}");
                }
                Console.WriteLine(items);
            }

            string[] FolderDetails = Directory.GetDirectories(DriveName);


            
        }
    }
}
