
namespace SLib23T1080087.Models.InputModels
{
    /// <summary>
    /// Chứa điều kiện tìm kiếm, lọc và phân trang đầu sách.
    /// </summary>
    public class BookFilterInput
    {
        /// <summary>
        /// Từ khóa tìm kiếm tương đối theo nhan đề chính.
        /// </summary>
        public string? Keyword { get; set; }

        /// <summary>
        /// Mã thể loại cần lọc.
        /// </summary>
        public int? CategoryId { get; set; }

        /// <summary>
        /// Mã tác giả cần lọc.
        /// </summary>
        public int? AuthorId { get; set; }

        /// <summary>
        /// Trạng thái sử dụng của đầu sách.
        /// Null: tất cả; True: đang sử dụng; False: ngừng sử dụng.
        /// </summary>
        public bool? IsActive { get; set; }

        /// <summary>
        /// Lọc theo tình trạng bản sao: available, out_of_stock, no_copies.
        /// </summary>
        public string? AvailabilityFilter { get; set; }

        /// <summary>
        /// Tiêu chí sắp xếp: newest, title, year_desc.
        /// </summary>
        public string? SortBy { get; set; }

        /// <summary>
        /// Trang hiện tại.
        /// </summary>
        public int Page { get; set; } = 1;

        /// <summary>
        /// Số đầu sách trên mỗi trang.
        /// </summary>
        public int PageSize { get; set; } = 10;
    }
}
