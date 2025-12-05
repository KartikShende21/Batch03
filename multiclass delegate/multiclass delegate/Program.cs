using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace multiclass_delegate
{

    delegate int caldisplay(int a, int b);

    internal class Program
    {
        static void Main(string[] args)

        {
            calculater obj=new calculater();
            caldisplay delobj = obj.add;
            Console.WriteLine("add is" + delobj(10,20));
            delobj = obj.sub;
            Console.WriteLine("sub is" + delobj(10, 20));
            delobj = obj.multi;
            Console.WriteLine("multi is" + delobj(10, 20));
            delobj = obj.divide;
            Console.WriteLine("multi is" + delobj(10, 20));



        }
    }
}
