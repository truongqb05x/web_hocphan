
using SLib23T1080087.Models.Entities;

namespace SLib23T1080087.Models.DTOs
{
    /// <summary>
    /// Biểu diễn thông tin đầy đủ của đầu sách,
    /// bao gồm thông tin nhà xuất bản, thể loại và tác giả.
    /// </summary>
    public class BookDTO : Book
    {
        /// <summary>
        /// Tên nhà xuất bản.
        /// </summary>
        public string? PublisherName { get; set; }

        /// <summary>
        /// Tên ngôn ngữ của đầu sách.
        /// </summary>
        public string? LanguageName { get; set; }

        /// <summary>
        /// Danh sách mã thể loại của đầu sách.
        /// </summary>
        public List<int> CategoryIds { get; set; } = new();

        /// <summary>
        /// Danh sách tên thể loại của đầu sách.
        /// </summary>
        public List<string> CategoryNames { get; set; } = new();

        /// <summary>
        /// Danh sách mã tác giả của đầu sách.
        /// </summary>
        public List<int> AuthorIds { get; set; } = new();

        /// <summary>
        /// Danh sách tên tác giả của đầu sách.
        /// </summary>
        public List<string> AuthorNames { get; set; } = new();

        /// <summary>
        /// Tổng số bản sao của đầu sách.
        /// </summary>
        public int TotalCopies { get; set; }

        /// <summary>
        /// Số bản sao đang có sẵn để cho mượn.
        /// </summary>
        public int AvailableCopies { get; set; }
    }
}
