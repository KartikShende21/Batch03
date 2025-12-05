using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeClassxample
{
    internal class Employee
    {
        public string EmployeeName { get; set; }
        public int EmployeeID { get; set; }
        public float EmployeeSalary { get; set; }
        //public int EmployeenName{ get; set; }
        //public int Employee2Id { get; set; }
        //public int Employee2salary { get; set; }

        public DateTime UpdatedOn { get; internal set; }
        public DateTime CreatedOn { get; internal set; }
        public string Employee2name { get; internal set; }
    }
}
