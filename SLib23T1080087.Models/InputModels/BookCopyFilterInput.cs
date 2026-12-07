
namespace SLib23T1080087.Models.InputModels
{
    /// <summary>
    /// Điều kiện tìm kiếm và lọc danh sách bản sao sách.
    /// </summary>
    public class BookCopyFilterInput
    {
        /// <summary>
        /// Tìm theo mã vạch hoặc nhan đề đầu sách.
        /// </summary>
        public string? Keyword { get; set; }

        /// <summary>
        /// Lọc theo đầu sách.
        /// </summary>
        public int? BookId { get; set; }

        /// <summary>
        /// Lọc theo vị trí lưu trữ.
        /// </summary>
        public int? LocationId { get; set; }

        /// <summary>
        /// Lọc theo trạng thái lưu thông.
        /// </summary>
        public string? CopyStatus { get; set; }

        /// <summary>
        /// Lọc theo tình trạng vật lý.
        /// </summary>
        public string? CopyCondition { get; set; }

        /// <summary>
        /// Trang hiện tại.
        /// </summary>
        public int Page { get; set; } = 1;

        /// <summary>
        /// Số bản ghi trên một trang.
        /// </summary>
        public int PageSize { get; set; } = 10;
    }
}
