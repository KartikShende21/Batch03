

using ITBOOSTUP.USM.Domain;

namespace ITBOOSTUP.USM.Domain
{
    public  class Role : BaseAuditableEntity
    {
        public string RoleName { get; set; } = string.Empty;
        public string? RoleDescription {  get; set; }
       
    }
}
