namespace SLib23T1080087.Models.DTOs
{
    /// <summary>
    /// Biểu diễn thông tin chi tiết đầu sách kèm danh sách bản sao và thống kê lưu thông.
    /// </summary>
    public class BookDetailDTO
    {
        /// <summary>
        /// Thông tin thư mục của đầu sách.
        /// </summary>
        public BookDTO Book { get; set; } = new();

        /// <summary>
        /// Danh sách các bản sao vật lý thuộc đầu sách.
        /// </summary>
        public List<BookCopyDTO> Copies { get; set; } = new();

        /// <summary>
        /// Tổng số bản sao hiện có trong hệ thống.
        /// </summary>
        public int TotalCopies => Copies.Count;

        /// <summary>
        /// Số bản sao đang có sẵn để cho mượn.
        /// </summary>
        public int AvailableCopies => Copies.Count(c => c.CopyStatus == "Available");

        /// <summary>
        /// Số bản sao đang được bạn đọc mượn.
        /// </summary>
        public int OnLoanCopies => Copies.Count(c => c.CopyStatus == "OnLoan");

        /// <summary>
        /// Số bản sao đang được đặt trước.
        /// </summary>
        public int ReservedCopies => Copies.Count(c => c.CopyStatus == "Reserved");

        /// <summary>
        /// Số bản sao bị mất hoặc ngừng lưu thông.
        /// </summary>
        public int UnavailableCopies => Copies.Count(c => c.CopyStatus == "Lost" || c.CopyStatus == "Withdrawn");

        /// <summary>
        /// Số bản sao bị hư hỏng cần bảo trì hoặc xử lý.
        /// </summary>
        public int DamagedCopies => Copies.Count(c => c.CopyCondition == "Damaged");

        /// <summary>
        /// Cho biết đầu sách có thể phục vụ mượn ngay hay không.
        /// </summary>
        public bool CanBorrow => Book.IsActive && AvailableCopies > 0;
    }
}
