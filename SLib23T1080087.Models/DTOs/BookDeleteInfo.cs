
namespace SLib23T1080087.Models.DTOs
{
    /// <summary>
    /// Thông tin các liên kết và điều kiện xóa của đầu sách.
    /// </summary>
    public class BookDeleteInfo
    {
        public int BookId { get; set; }

        public string Title { get; set; } = string.Empty;

        public int AuthorCount { get; set; }

        public int CategoryCount { get; set; }

        public int CopyCount { get; set; }

        public bool HasRelations =>
            AuthorCount > 0 || CategoryCount > 0;

        public bool CanDelete => CopyCount == 0;
    }
}
