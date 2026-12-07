namespace SLib23T1080087.Models.Entities;

/// <summary>
/// Đại diện cho thông tin thư mục của một đầu sách, không phải một bản sao vật lý cụ thể.
/// </summary>
public class Book
{
    /// <summary>Mã định danh duy nhất của đầu sách.</summary>
    public int BookId { get; set; }

    /// <summary>Mã ISBN của sách; có thể không có.</summary>
    public string? ISBN { get; set; }

    /// <summary>Tên sách.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Phụ đề của sách; có thể không có.</summary>
    public string? Subtitle { get; set; }

    /// <summary>Mã nhà xuất bản; có thể không có.</summary>
    public int? PublisherId { get; set; }

    /// <summary>Mã ngôn ngữ của sách; có thể không có.</summary>
    public int? LanguageId { get; set; }

    /// <summary>Năm xuất bản; có thể không có.</summary>
    public short? PublicationYear { get; set; }

    /// <summary>Thông tin lần xuất bản hoặc ấn bản; có thể không có.</summary>
    public string? Edition { get; set; }

    /// <summary>Nội dung mô tả sách; có thể không có.</summary>
    public string? Description { get; set; }

    /// <summary>Tổng số trang của sách; có thể không có.</summary>
    public int? PageCount { get; set; }

    /// <summary>Đường dẫn đến ảnh bìa sách; có thể không có.</summary>
    public string? CoverImagePath { get; set; }

    /// <summary>Cho biết đầu sách có đang được sử dụng hay không.</summary>
    public bool IsActive { get; set; }

    /// <summary>Thời điểm tạo bản ghi đầu sách.</summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>Thời điểm cập nhật thông tin đầu sách gần nhất; có thể chưa được cập nhật.</summary>
    public DateTime? UpdatedAt { get; set; }
}
