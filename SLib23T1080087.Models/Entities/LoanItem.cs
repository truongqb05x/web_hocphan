namespace SLib23T1080087.Models.Entities;

/// <summary>
/// Đại diện cho một bản sao sách thuộc một phiếu mượn, bao gồm hạn trả và thông tin trả sách.
/// </summary>
public class LoanItem
{
    /// <summary>Mã định danh duy nhất của chi tiết phiếu mượn.</summary>
    public int LoanItemId { get; set; }

    /// <summary>Mã phiếu mượn chứa chi tiết này.</summary>
    public int LoanId { get; set; }

    /// <summary>Mã bản sao sách được mượn.</summary>
    public int BookCopyId { get; set; }

    /// <summary>Thời điểm đến hạn trả bản sao sách.</summary>
    public DateTime DueAt { get; set; }

    /// <summary>Thời điểm trả sách thực tế; null khi sách chưa được trả.</summary>
    public DateTime? ReturnedAt { get; set; }

    /// <summary>Trạng thái chi tiết mượn: Borrowed, Returned hoặc Lost.</summary>
    public string ItemStatus { get; set; } = "Borrowed";

    /// <summary>Tình trạng bản sao khi trả: New, Good, Fair hoặc Damaged; có thể không có.</summary>
    public string? ReturnCondition { get; set; }

    /// <summary>Ghi chú bổ sung về chi tiết mượn/trả; có thể không có.</summary>
    public string? Notes { get; set; }
}
