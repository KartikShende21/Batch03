using System;
using System.Collections.Generic;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Logger;
namespace FileManegemrntLog
{
    public class Program
    {
        static void Main(string[] args)
        {
            string Folderpath = "C:\\Users\\Pooja\\source\\KartikShende1.txt";
            File.Create("C:\\Users\\Pooja\\source\\KartikShende.txt");
            log.INFO("INFO msg");
            log.ERROR("ERROR msg");
            log.Debug("Debug msg");
        }
    }
}
