using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITBOOSTUP.USM.Application.DTO
{
    public class RoleDto
    {
        public int Id { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public string? RoleDescription { get; set; } 
        public bool IsActive { get; set; }
    }
    public class RoleListDto
    {
        public int Id { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public string? RoleDescription { get; set; }
        public bool IsActive { get; set; }
    }
    public class RoleExportDto
    {
        public int Id { get; set; }
        [DisplayName("Role Name")]
        public string RoleName { get; set; } = string.Empty;
        [DisplayName("Role Description")]
        public string? RoleDescription { get; set; }
        [DisplayName("Active")]
        public bool IsActive { get; set; }
        [DisplayName("Updated By")]
        public string updatedBy { get; set; }=string.Empty;
        [DisplayName("Updated On")]
        public DateTime UpdatedOn { get; set; }

    }
}
