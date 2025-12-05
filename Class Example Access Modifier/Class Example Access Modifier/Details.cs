using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Class_Example_Access_Modifier
{
    
        public class CardDetails
        {
            public int GetATMPin()
            {
                return 0994;
            }

            private int getBalance()
            {
                return 10000;
            }

            public int Balance()
            {
                return getBalance();
            }
        }
}
