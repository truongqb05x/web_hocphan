namespace SLib23T1080087.Models.Entities;

/// <summary>
/// Đại diện cho vị trí lưu trữ sách vật lý trong thư viện.
/// </summary>
public class Location
{
    /// <summary>Mã định danh duy nhất của vị trí lưu trữ.</summary>
    public int LocationId { get; set; }

    /// <summary>Mã vị trí duy nhất, dùng để tra cứu vị trí.</summary>
    public string LocationCode { get; set; } = string.Empty;

    /// <summary>Tên mô tả của vị trí lưu trữ.</summary>
    public string LocationName { get; set; } = string.Empty;

    /// <summary>Tầng lưu trữ; có thể không có.</summary>
    public string? Floor { get; set; }

    /// <summary>Phòng lưu trữ; có thể không có.</summary>
    public string? Room { get; set; }

    /// <summary>Kệ lưu trữ; có thể không có.</summary>
    public string? Shelf { get; set; }

    /// <summary>Mô tả bổ sung về vị trí lưu trữ; có thể không có.</summary>
    public string? Description { get; set; }

    /// <summary>Cho biết vị trí lưu trữ có đang được sử dụng hay không.</summary>
    public bool IsActive { get; set; }
}
