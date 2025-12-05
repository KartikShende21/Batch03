using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace static_constructor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            EMP eMP = new EMP();   
            //eMP.GetMassage();
            EMP Obj1= new EMP(eMP);
            //Obj1.GetMassage();
            Console.ReadLine();
        }
    }
}
