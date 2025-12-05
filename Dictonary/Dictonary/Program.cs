using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dictonary
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SortedList<int, string> roomType = new SortedList<int, string>();
            roomType.Add(1, "1bhk");
            roomType.Add(2, "2bhk");
            roomType.Add(3, "3bhbk");
            if(roomType.Count>0)
            {
                foreach(var room  in roomType)
                {
                    Console.WriteLine("Room Id" + room.Key + "Room name" + room.Value);
                }
                Console.ReadLine();
            }
        }
    }
}
