using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace patterncode
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // int rows = 5; // Number of rows
            //for (int i = 1; i <= rows; i++)
            //{
            //    for (int j = 1; j <= i; j++)
            //   {
            //      Console.Write("*");
            // }
            //Console.WriteLine();
            //}
            //int[] number = { 1, 2,3};
            //Console.WriteLine("first arry" + number[0]);
            //Console.WriteLine("second arry" + number[1]);
            //Console.WriteLine("third arry" + number[2]);
 
            //for (int i = 0; i < number.Length; i++)
            //{
              //  Console.WriteLine($"Element at index "+ i + ":" + number[i]);
            //}

            string[] Fruit = { "Apple", "Duoble Apple", "Chote Apple", "Bade Apple", "Mote Apple", "Milky Apple" };
           for (int a = 0;a < Fruit.Length; a++) 
            {
                Console.WriteLine(Fruit);
            }

            Console.ReadLine();
        }
    }
}
