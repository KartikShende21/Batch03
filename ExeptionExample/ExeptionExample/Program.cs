using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExeptionExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Enter First Number = ");
                int firstNumber = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Enter second Number = ");
                int secondNumber = Convert.ToInt32(Console.ReadLine());

                int result = firstNumber + secondNumber;
                Console.WriteLine("Additon =" +result);
                Console.ReadLine();

            }
            catch (Exception ex)
            {
               // Console.WriteLine("Error" + ex.Message);
               // Console.WriteLine(" Inner Exeption" + ex.InnerException);
                Console.WriteLine("Catch Block Executed");
                throw ex;// throw used to throw the errors to user
               // catch Block is executed when the errors occurs in run time


            }
            finally
            {
                Console.WriteLine("Finally Block Executed");

                // finally block is executed when the try Block runs succesfully
            }
            Console.ReadLine() ;
        }
    }
}
