using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bank
{
    public  class roomservice
    {
        public string paintaingservice()
        {
            return "paint";
        }
        private string cleaningservice()
        {
            return "clean";
        }
        public string services()
        {
            return cleaningservice();//private function is called through publiuc function
        }
    }
}
