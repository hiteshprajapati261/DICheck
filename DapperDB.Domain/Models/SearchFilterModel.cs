namespace DapperDB.Domain.Models
{
    public class SearchFilterModel
    {
        public string SearchText { get; set; } = null!;
        public int PageNo { get; set; }
        public int PageSize { get; set; }
        public string SortOrder { get; set; } = null!;
        public string SortColumn { get; set; } = null!;
    }
}
