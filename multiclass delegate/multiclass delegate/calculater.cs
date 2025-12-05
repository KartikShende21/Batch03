using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace multiclass_delegate
{
    public  class calculater
    {
        public int add(int a,int b)
        {
            return a + b;
           
        }
        public int sub(int a, int b)
        {
            return a - b;

        }
        public int multi(int a, int b)
        {
            return a * b;

        }
        public int divide(int a, int b)
        {
            return a / b;

        }

    }
}
