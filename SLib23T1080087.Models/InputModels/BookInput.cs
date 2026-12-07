
using SLib23T1080087.Models.Entities;

namespace SLib23T1080087.Models.InputModels
{
    /// <summary>
    /// Chứa dữ liệu đầu vào khi thêm hoặc cập nhật đầu sách.
    /// </summary>
    public class BookInput : Book
    {
        /// <summary>
        /// Danh sách mã thể loại được gán cho đầu sách.
        /// </summary>
        public List<int> CategoryIds { get; set; } = new();

        /// <summary>
        /// Danh sách mã tác giả được gán cho đầu sách.
        /// </summary>
        public List<int> AuthorIds { get; set; } = new();
    }
}
