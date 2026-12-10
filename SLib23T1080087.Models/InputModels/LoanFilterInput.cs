namespace SLib23T1080087.Models.InputModels
{
    /// <summary>
    /// Điều kiện tìm kiếm và lọc danh sách phiếu mượn.
    /// </summary>
    public class LoanFilterInput
    {
        public string? Keyword { get; set; }
        public int? MemberId { get; set; }
        public string? LoanStatus { get; set; }
        public bool OnlyOverdue { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
