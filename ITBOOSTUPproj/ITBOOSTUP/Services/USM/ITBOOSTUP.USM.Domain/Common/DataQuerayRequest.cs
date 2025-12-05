

namespace ITBOOSTUP.USM.Domain
{
    public class DataQuerayRequest
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int SortOrder { get; set; }
        public string SortCplumName { get; set; } = string.Empty;
    }
}
