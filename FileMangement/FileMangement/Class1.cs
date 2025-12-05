using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileMangement
{
    public static class Class1
    {
        public static bool CheckExist(string folderPath)
        {
            if (Directory.Exists(folderPath))
                return true;
            else
                return false;
        }
         public static void Createfolder(string folderPath)
        {
            if(!CheckExist(folderPath))
                Directory.CreateDirectory(folderPath);  
        }
        public static void Deletefolder(string folderPath)
        {
            if (!CheckExist(folderPath))    
                Directory.Delete(folderPath, true);
        }

    }
}
