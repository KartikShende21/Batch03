using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace arry
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                int[] a= { 1, 2, 3 };
                Console.WriteLine(args[0]);
            }
            catch (Exception ex)
            {
                //Console.WriteLine(ex.ToString());
                //Console.WriteLine("Error" + ex.Message);
                //Console.WriteLine("error expection" + ex.InnerException.Message);
                Console.WriteLine("catch block exicuted");
                throw ex;
            }
            finally
            {
                Console.WriteLine("in finaly complere");
            }
        }
    }
}
