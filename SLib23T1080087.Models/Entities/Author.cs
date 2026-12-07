namespace SLib23T1080087.Models.Entities;

/// <summary>
/// Đại diện cho tác giả của một hoặc nhiều cuốn sách.
/// </summary>
public class Author
{
    /// <summary>Mã định danh duy nhất của tác giả.</summary>
    public int AuthorId { get; set; }

    /// <summary>Họ tên tác giả.</summary>
    public string AuthorName { get; set; } = string.Empty;

    /// <summary>Thông tin tiểu sử của tác giả; có thể không có.</summary>
    public string? Biography { get; set; }

    /// <summary>Ngày sinh của tác giả; có thể không có.</summary>
    public DateTime? BirthDate { get; set; }

    /// <summary>Ngày mất của tác giả; có thể không có.</summary>
    public DateTime? DeathDate { get; set; }

    /// <summary>Cho biết thông tin tác giả có đang được sử dụng hay không.</summary>
    public bool IsActive { get; set; }
}
