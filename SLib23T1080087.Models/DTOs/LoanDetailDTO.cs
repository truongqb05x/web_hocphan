namespace SLib23T1080087.Models.DTOs
{
    /// <summary>
    /// Biểu diễn thông tin đầy đủ của một phiếu mượn và danh sách bản sao thuộc phiếu đó.
    /// </summary>
    public class LoanDetailDTO
    {
        public LoanDTO Loan { get; set; } = new();
        public List<LoanItemDTO> Items { get; set; } = new();
    }
}
