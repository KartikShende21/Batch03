using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using 
using System.Collections;
namespace

namespace Array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Array Example");
            int[] num = { 1, 2, 3 };
            
            //Console.WriteLine("First Index" + num[0]);
            //Console.WriteLine("Second Index" + num[1]);
            //Console.WriteLine("Third Index" + num[3]);
            // Console.ReadLine();


            for (int i = 0; i < num.Length; i++)
            { 
                Console.WriteLine("Array Index" + i + "Value" +num[i]);

            }

            Console.WriteLine("Array String Example");
            string[] week = new string[7] { "Mon", "Tue", "Wed", "Thu", "fri", "Sat", "Sun" };
            for(int i = 0;i < week.Length;i++)
            {
                Console.WriteLine("Array Index" + i + "Value" + week[i]);
            }

            foreach(var days in week)
            {
                Console.WriteLine("WeekDays Value " + days);
            }

            Console.WriteLine("Array List Example");
            ArrayList currencies new ArrayList();
            
            currencies.Add("Doller");
            foreach(var currency in currencies) 
                {
                Console.WriteLine("Currency Available in World " + currency);

                }

            Console.ReadLine();foreach (var currency in currencies) ;

                
                
        }
    }
}
