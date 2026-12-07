namespace SLib23T1080087.Models.Entities;

/// <summary>
/// Đại diện cho loại thẻ hoặc nhóm độc giả và các giới hạn mượn sách tương ứng.
/// </summary>
public class MemberType
{
    /// <summary>Mã định danh duy nhất của loại độc giả.</summary>
    public int MemberTypeId { get; set; }

    /// <summary>Tên loại độc giả.</summary>
    public string TypeName { get; set; } = string.Empty;

    /// <summary>Số lượt mượn đang hoạt động tối đa mà độc giả thuộc loại này được phép có.</summary>
    public int MaxActiveLoans { get; set; } = 3;

    /// <summary>Số ngày mượn tiêu chuẩn cho mỗi lượt mượn.</summary>
    public int LoanPeriodDays { get; set; } = 14;

    /// <summary>Số lần gia hạn tối đa được phép.</summary>
    public int MaxRenewals { get; set; }

    /// <summary>Cho biết loại độc giả có đang được áp dụng hay không.</summary>
    public bool IsActive { get; set; }
}
