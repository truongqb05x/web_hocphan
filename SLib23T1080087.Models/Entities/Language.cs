namespace SLib23T1080087.Models.Entities;

/// <summary>
/// Đại diện cho ngôn ngữ được sử dụng để phân loại sách trong thư viện.
/// </summary>
public class Language
{
    /// <summary>Mã định danh duy nhất của ngôn ngữ.</summary>
    public int LanguageId { get; set; }

    /// <summary>Mã ngôn ngữ, chẳng hạn vi hoặc en.</summary>
    public string LanguageCode { get; set; } = string.Empty;

    /// <summary>Tên đầy đủ của ngôn ngữ.</summary>
    public string LanguageName { get; set; } = string.Empty;

    /// <summary>Cho biết ngôn ngữ có đang được sử dụng hay không.</summary>
    public bool IsActive { get; set; }
}
