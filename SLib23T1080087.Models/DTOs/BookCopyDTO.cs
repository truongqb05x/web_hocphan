
using SLib23T1080087.Models.Entities;

namespace SLib23T1080087.Models.DTOs
{
    /// <summary>
    /// Thông tin bản sao sách kèm thông tin đầu sách và vị trí lưu trữ.
    /// </summary>
    public class BookCopyDTO : BookCopy
    {
        /// <summary>
        /// Nhan đề chính của đầu sách.
        /// </summary>
        public string BookTitle { get; set; } = string.Empty;

        /// <summary>
        /// ISBN của đầu sách.
        /// </summary>
        public string? ISBN { get; set; }

        /// <summary>
        /// Tên vị trí lưu trữ.
        /// </summary>
        public string? LocationName { get; set; }
    }
}
