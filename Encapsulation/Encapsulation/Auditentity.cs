using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Encapsulation;

namespace encapsulation
{
    public  class AuditEntity 
    {
        public int createdBy{ get; set; }
        public DateTime createdOn { get; set; }
        public DateTime ModifiedOn { get; set; }

        public int ModifiedBy { get; set; }
    }
}
