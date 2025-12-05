using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sampleapp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            sampleapplication StatusObj = new sampleapplication();
            string name = "Hello Team";
            Console.WriteLine("Length of the string is:" + name.Length);
            Console.WriteLine("Uppercase of the string is :" + name.ToUpper());
            Console.WriteLine("Uppercase of the string is :" + name.ToLower());

            string Status = "Approves";
            string requestType = "Web";
           
            if (StatusObj.GetStatus().Trim().ToLower() == Status.ToLower().Trim()&& StatusObj.requestType()==requestType)
            {
                Console.WriteLine("Request update sucessfily");
            }
            else
            {
                Console.WriteLine("Request is still inprogrees code");
            }
            Console.ReadLine();
        }
    }
}
