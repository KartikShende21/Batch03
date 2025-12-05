using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ListExp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> fruits = new List<string>();

            
            fruits.Add("Apple");
            fruits.Add("Banana");
            fruits.Add("Cherry");
            fruits.Add("Mango");
            fruits.Add("Strawberry");

    
            Console.WriteLine("List of fruits:");
            foreach (string fruit in fruits)
            {
                Console.WriteLine(fruit);
            }

        }
    }
}
