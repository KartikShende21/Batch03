using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITBOOSTUP.USM.Domain.Common.Interface
{
    public class IAuditableEntity 
    {
      int ? CreatedBy { get; set; }
        DateTime? CreatedOn { get; set; }
        int ? UpdatedBy { get; set; }
        DateTime? UpdatedOn { get; set; }

    }
}
