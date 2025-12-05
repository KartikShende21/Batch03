using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Encapsulation
{
    public class Employee : AuditClass
    {
        public string EmpName {  get; set; }
        public string EmpEmail { get; set; }
        public int EmpMobile { get; set; }
    }
}
