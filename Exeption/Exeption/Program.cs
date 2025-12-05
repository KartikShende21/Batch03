using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exeption
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("enter fisrt no");
                int number = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("second fisrt no");
                int number2 = Convert.ToInt32(Console.ReadLine());

                int result = number + number2;
                Console.WriteLine("Addition= " + result);
        
            }
            catch (Exception)
            {

            }
            finally
            {
                Console.WriteLine("finaly block executed");
            }
            Console.ReadLine();
        }
    }
}
