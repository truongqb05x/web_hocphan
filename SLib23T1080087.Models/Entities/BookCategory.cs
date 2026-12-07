namespace SLib23T1080087.Models.Entities;

/// <summary>
/// Đại diện cho mối liên kết giữa một đầu sách và một thể loại.
/// Khóa chính của bảng gồm BookId và CategoryId.
/// </summary>
public class BookCategory
{
    /// <summary>Mã đầu sách trong mối liên kết.</summary>
    public int BookId { get; set; }

    /// <summary>Mã thể loại được gán cho đầu sách.</summary>
    public int CategoryId { get; set; }
}
