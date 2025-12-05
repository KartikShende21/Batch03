

using System;
using System.Collections;

namespace sorted_list
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("non generic example");
            SortedList sortedList = new SortedList();
            sortedList.Add(1,"usa");
            sortedList.Add(2, "india");
            sortedList.Add(3, "lunddon");


            if(sortedList.Count > 0)
            {
                foreach (var item in sortedList)
                {
                    Console.WriteLine(item + " " + item);
                }
               
            }
            Console.ReadLine();
            
        }
    }
}
