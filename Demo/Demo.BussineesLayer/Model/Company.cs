using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BussineesLayer.Model
{
    public class Company
    {
        [Required]
        public int Id { get; set; }
        public string CompanyName { get; set; } = null!;
        public string Address { get; set; } = null!;
        
    }
}
