namespace SLib23T1080087.Models.Entities;

/// <summary>
/// Đại diện cho độc giả đăng ký sử dụng dịch vụ của thư viện.
/// </summary>
public class Member
{
    /// <summary>Mã định danh duy nhất của độc giả.</summary>
    public int MemberId { get; set; }

    /// <summary>Mã độc giả duy nhất dùng để nhận diện độc giả.</summary>
    public string MemberCode { get; set; } = string.Empty;

    /// <summary>Mã loại độc giả áp dụng cho độc giả này.</summary>
    public int MemberTypeId { get; set; }

    /// <summary>Họ và tên đầy đủ của độc giả.</summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>Ngày sinh của độc giả; có thể không có.</summary>
    public DateTime? DateOfBirth { get; set; }

    /// <summary>Giới tính: Male, Female hoặc Other; có thể không có.</summary>
    public string? Gender { get; set; }

    /// <summary>Địa chỉ email của độc giả; có thể không có.</summary>
    public string? Email { get; set; }

    /// <summary>Số điện thoại của độc giả; có thể không có.</summary>
    public string? Phone { get; set; }

    /// <summary>Địa chỉ liên hệ của độc giả; có thể không có.</summary>
    public string? Address { get; set; }

    /// <summary>Tên cơ quan, trường học hoặc tổ chức của độc giả; có thể không có.</summary>
    public string? Organization { get; set; }

    /// <summary>Thời điểm độc giả đăng ký thành viên.</summary>
    public DateTime RegisteredAt { get; set; }

    /// <summary>Ngày hết hạn tư cách thành viên; có thể không có.</summary>
    public DateTime? ExpiredAt { get; set; }

    /// <summary>Trạng thái thành viên: Active, Suspended, Expired hoặc Closed.</summary>
    public string MemberStatus { get; set; } = "Active";

    /// <summary>Ghi chú bổ sung về độc giả; có thể không có.</summary>
    public string? Notes { get; set; }
}
