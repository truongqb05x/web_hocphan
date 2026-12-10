using SLib23T1080087.Models.Entities;

namespace SLib23T1080087.Models.DTOs
{
    /// <summary>
    /// Biểu diễn thông tin tóm tắt phiếu mượn kèm thông tin độc giả, nhân viên và thống kê chi tiết.
    /// </summary>
    public class LoanDTO : Loan
    {
        public string MemberCode { get; set; } = string.Empty;
        public string MemberFullName { get; set; } = string.Empty;
        public string MemberTypeName { get; set; } = string.Empty;
        public string? EmployeeName { get; set; }

        public int TotalItems { get; set; }
        public int BorrowedCount { get; set; }
        public int ReturnedCount { get; set; }
        public int LostCount { get; set; }
        public int OverdueCount { get; set; }
        public DateTime? NearestDueAt { get; set; }
    }
}
