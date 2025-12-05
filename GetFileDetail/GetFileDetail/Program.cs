using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace fileDetail
{
    internal class Program
    {
        static void Main(string[] args)
        {

            string FolderPath = "c\\KYC";
            string[] FileDetil=Directory.GetFiles(FolderPath);
            Console.WriteLine("Total File" + fileDetail.count());

            foreach (string file in FileDetil)
            {
                Console.WriteLine(file);
            }
            Console.WriteLine("Drive ample");
            string DriveName = "c:\\";
            DriveInfo[] obj = DriveInfo.GetDrives();
            foreach (var item in DriveName)
            {
                Console.WriteLine(item);   
            }
            string[]FolderDetails = Directory.GetDirectories(FolderPath);
        }
    }
}

