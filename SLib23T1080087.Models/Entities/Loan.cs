namespace SLib23T1080087.Models.Entities;

/// <summary>
/// Đại diện cho một phiếu mượn sách của độc giả.
/// Chi tiết từng bản sao được mượn được lưu trong LoanItem.
/// </summary>
public class Loan
{
    /// <summary>Mã định danh duy nhất của phiếu mượn.</summary>
    public int LoanId { get; set; }

    /// <summary>Mã phiếu mượn duy nhất, dùng để tra cứu phiếu mượn.</summary>
    public string LoanCode { get; set; } = string.Empty;

    /// <summary>Mã độc giả thực hiện lượt mượn.</summary>
    public int MemberId { get; set; }

    /// <summary>Mã nhân viên xử lý phiếu mượn; có thể không có.</summary>
    public int? EmployeeId { get; set; }

    /// <summary>Thời điểm lập hoặc ghi nhận phiếu mượn.</summary>
    public DateTime BorrowedAt { get; set; }

    /// <summary>Trạng thái phiếu mượn: Active, Completed hoặc Cancelled.</summary>
    public string LoanStatus { get; set; } = "Active";

    /// <summary>Ghi chú bổ sung cho phiếu mượn; có thể không có.</summary>
    public string? Notes { get; set; }
}
