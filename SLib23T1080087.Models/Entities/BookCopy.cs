namespace SLib23T1080087.Models.Entities;

/// <summary>
/// Đại diện cho một bản sao vật lý cụ thể của đầu sách trong thư viện.
/// Mỗi bản sao có mã vạch riêng và trạng thái lưu thông riêng.
/// </summary>
public class BookCopy
{
    /// <summary>Mã định danh duy nhất của bản sao sách.</summary>
    public int BookCopyId { get; set; }

    /// <summary>Mã đầu sách mà bản sao này thuộc về.</summary>
    public int BookId { get; set; }

    /// <summary>Mã vạch duy nhất của bản sao sách.</summary>
    public string Barcode { get; set; } = string.Empty;

    /// <summary>Mã vị trí đang lưu bản sao; có thể không được gán vị trí.</summary>
    public int? LocationId { get; set; }

    /// <summary>Ngày thư viện tiếp nhận hoặc mua bản sao; có thể không có.</summary>
    public DateTime? AcquisitionDate { get; set; }

    /// <summary>Giá tiếp nhận hoặc mua bản sao; có thể không có.</summary>
    public decimal? AcquisitionPrice { get; set; }

    /// <summary>Tình trạng vật lý của bản sao: New, Good, Fair hoặc Damaged.</summary>
    public string CopyCondition { get; set; } = "Good";

    /// <summary>Trạng thái lưu thông của bản sao: Available, OnLoan, Reserved, Lost hoặc Withdrawn.</summary>
    public string CopyStatus { get; set; } = "Available";

    /// <summary>Ghi chú bổ sung về bản sao sách; có thể không có.</summary>
    public string? Notes { get; set; }
}
