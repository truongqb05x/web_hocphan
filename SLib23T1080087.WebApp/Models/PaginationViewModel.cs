namespace SLib23T1080087.WebApp.Models
{
    /// <summary>
    /// Dữ liệu dùng chung cho partial phân trang.
    /// </summary>
    public class PaginationViewModel
    {
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public string Action { get; set; } = "Index";
        public IDictionary<string, object?> RouteValues { get; set; } = new Dictionary<string, object?>();
    }
}
