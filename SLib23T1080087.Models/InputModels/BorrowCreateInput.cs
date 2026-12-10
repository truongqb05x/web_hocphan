namespace SLib23T1080087.Models.InputModels
{
    /// <summary>
    /// Dữ liệu đầu vào khi lập phiếu mượn sách mới.
    /// </summary>
    public class BorrowCreateInput
    {
        public int MemberId { get; set; }
        public int? EmployeeId { get; set; }
        public int? LoanPeriodDays { get; set; }
        public string? Notes { get; set; }
        public List<int> BookCopyIds { get; set; } = new();
    }
}
