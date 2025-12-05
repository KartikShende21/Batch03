using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace empclass
{
    internal class Employees
    {
        int a;
        public Employees() {
            a = 0;
        }
        public void Message()

        {
            Console.WriteLine("Hello");
            Console.ReadLine();
        }
        public int Message(int a)
        {
            return a;
            Console.ReadLine();
        }
        public Employees(int a)
        {
            a = 10;
        }

    }
}
