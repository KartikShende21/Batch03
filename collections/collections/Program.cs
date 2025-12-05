using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace collections
{
    //generic collections
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int>();//to store generic collection
            numbers.Add(1);
            numbers.Add(2);
            numbers.Add(3);
            numbers.Add(4);
            numbers.Add(5);


            //we can print like this also
            Console.WriteLine(numbers[0]);


            //we can use foreach loop also
            Console.WriteLine("elements in list are");
            foreach (int number in numbers)
            {
                Console.WriteLine(number);
            }

        }
    }
}
