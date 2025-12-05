using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace switch_example_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter Numbers for Cars");
            int num = Convert.ToInt32(Console.ReadLine());

            switch (num)
            {

                case 1:
                    Console.WriteLine("Fortuner");
                    break;

                case 2:
                    Console.WriteLine("BMW");
                    break;

                case 3:
                    Console.WriteLine("Thar");
                    break;

                case 4:
                    Console.WriteLine("Mercedes");
                    break;

                case 5:
                    Console.WriteLine("Ferrari");
                    break;



                default:
                    Console.WriteLine("Invalid Num");
                    break;

            }
        }
    }
}
