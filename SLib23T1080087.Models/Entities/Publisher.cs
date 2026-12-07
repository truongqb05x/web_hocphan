namespace SLib23T1080087.Models.Entities;

/// <summary>
/// Đại diện cho nhà xuất bản cung cấp hoặc phát hành sách trong thư viện.
/// </summary>
public class Publisher
{
    /// <summary>Mã định danh duy nhất của nhà xuất bản.</summary>
    public int PublisherId { get; set; }

    /// <summary>Tên nhà xuất bản.</summary>
    public string PublisherName { get; set; } = string.Empty;

    /// <summary>Địa chỉ của nhà xuất bản; có thể không có.</summary>
    public string? Address { get; set; }

    /// <summary>Số điện thoại liên hệ của nhà xuất bản; có thể không có.</summary>
    public string? Phone { get; set; }

    /// <summary>Địa chỉ email của nhà xuất bản; có thể không có.</summary>
    public string? Email { get; set; }

    /// <summary>Địa chỉ website của nhà xuất bản; có thể không có.</summary>
    public string? Website { get; set; }

    /// <summary>Cho biết nhà xuất bản có đang hoạt động hay không.</summary>
    public bool IsActive { get; set; }

    /// <summary>Thời điểm tạo bản ghi nhà xuất bản.</summary>
    public DateTime CreatedAt { get; set; }
}
