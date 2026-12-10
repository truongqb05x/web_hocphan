using SLib23T1080087.Models.Entities;

namespace SLib23T1080087.Models.DTOs
{
    /// <summary>
    /// Biểu diễn chi tiết một bản sao trong phiếu mượn kèm thông tin đầu sách và độc giả.
    /// </summary>
    public class LoanItemDTO : LoanItem
    {
        public string LoanCode { get; set; } = string.Empty;
        public DateTime BorrowedAt { get; set; }
        public int MemberId { get; set; }
        public string MemberCode { get; set; } = string.Empty;
        public string MemberFullName { get; set; } = string.Empty;

        public int BookId { get; set; }
        public string BookTitle { get; set; } = string.Empty;
        public string? ISBN { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string? LocationName { get; set; }
        public string CurrentCopyCondition { get; set; } = string.Empty;

        public bool IsOverdue => ItemStatus == "Borrowed" && DueAt < DateTime.Now;

        public int OverdueDays => IsOverdue
            ? Math.Max(1, (int)(DateTime.Today - DueAt.Date).TotalDays)
            : 0;
    }
}
