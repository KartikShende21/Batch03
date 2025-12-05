
using ITBOOSTUP.USM.Domain.Common;
using ITBOOSTUP.USM.Domain.Common.Interface;

namespace ITBOOSTUP.USM.Domain
{
    public class BaseAuditableEntity : BaseEvent, IAuditableEntity
    {
        public int Id { get; set; }
        public int? CreatedBy {  get; set; }
        public DateTime? CreatedOn { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        //public bool IsActive {  get; set; }


    }
}
