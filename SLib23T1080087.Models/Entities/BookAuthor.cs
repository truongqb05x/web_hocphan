namespace SLib23T1080087.Models.Entities;

/// <summary>
/// Đại diện cho mối liên kết giữa một đầu sách và một tác giả.
/// Khóa chính của bảng gồm BookId và AuthorId.
/// </summary>
public class BookAuthor
{
    /// <summary>Mã đầu sách trong mối liên kết.</summary>
    public int BookId { get; set; }

    /// <summary>Mã tác giả trong mối liên kết.</summary>
    public int AuthorId { get; set; }

    /// <summary>Thứ tự hiển thị hoặc thứ tự đóng góp của tác giả; giá trị phải lớn hơn 0.</summary>
    public short AuthorOrder { get; set; } = 1;

    /// <summary>Vai trò hoặc hình thức đóng góp của tác giả cho đầu sách; có thể không có.</summary>
    public string? Contribution { get; set; }
}
