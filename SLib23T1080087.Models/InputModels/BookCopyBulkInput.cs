namespace SLib23T1080087.Models.InputModels
{
    /// <summary>
    /// Dữ liệu đầu vào khi thêm hàng loạt bản sao sách.
    /// </summary>
    public class BookCopyBulkInput
    {
        public int BookId { get; set; }

        public int Quantity { get; set; } = 10;

        public string BarcodePrefix { get; set; } = "BC-";

        public int StartNumber { get; set; } = 1;

        public int NumberPadding { get; set; } = 6;

        public int? LocationId { get; set; }

        public DateTime? AcquisitionDate { get; set; } = DateTime.Today;

        public decimal? AcquisitionPrice { get; set; }

        public string CopyCondition { get; set; } = "Good";

        public string CopyStatus { get; set; } = "Available";

        public string? Notes { get; set; }
    }
}
