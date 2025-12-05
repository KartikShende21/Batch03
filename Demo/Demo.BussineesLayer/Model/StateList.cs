using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BussineesLayer.Model
{
    internal class StateList : AuditEntity
    {
        public int StateId { get; set; }
        public int CountryId { get; set; }
        public string CountryName { get; set; }
        public string StateName { get; set; }
        public string StateDescription { get; set; }
    }
}
