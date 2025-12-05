
using ITBOOSTUP.USM.Application.DTO;
using ITBOOSTUP.USM.Domain;

namespace ITBOOSTUP.USM.Application.Interface
{
    public interface IRoleService
    {
        public int Create (RoleDto role);
        public int Update (RoleDto role);
        public List<RoleListDto>List (DataQuerayRequest requestQueary);
        public RoleDto GetById (int id);
        public List<RoleExportDto> Export(ExportQuerayRequest requestQueary);
        public List<ListItemDto> Get();
        object Export(DataQuerayRequest requestQueary);
    }
}
