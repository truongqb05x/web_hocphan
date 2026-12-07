
namespace SLib23T1080087.Models.DTOs
{
    /// <summary>
    /// Thông tin kiểm tra điều kiện xóa bản sao sách.
    /// </summary>
    public class BookCopyDeleteInfo
    {
        /// <summary>
        /// Mã bản sao.
        /// </summary>
        public int BookCopyId { get; set; }

        /// <summary>
        /// Mã vạch bản sao.
        /// </summary>
        public string Barcode { get; set; } = string.Empty;

        /// <summary>
        /// Nhan đề đầu sách.
        /// </summary>
        public string BookTitle { get; set; } = string.Empty;

        /// <summary>
        /// Tổng số dòng lịch sử mượn liên quan đến bản sao.
        /// </summary>
        public int LoanItemCount { get; set; }

        /// <summary>
        /// Số lượt mượn hiện đang chưa trả.
        /// </summary>
        public int ActiveLoanCount { get; set; }

        /// <summary>
        /// Chỉ được xóa khi bản sao chưa có lịch sử mượn.
        /// </summary>
        public bool CanDelete => LoanItemCount == 0;
    }
}
