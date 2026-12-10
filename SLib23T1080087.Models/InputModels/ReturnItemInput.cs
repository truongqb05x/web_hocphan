namespace SLib23T1080087.Models.InputModels
{
    /// <summary>
    /// Dữ liệu đầu vào khi xử lý trả hoặc báo mất một bản sao đang mượn.
    /// </summary>
    public class ReturnItemInput
    {
        public int LoanItemId { get; set; }
        public string ItemStatus { get; set; } = "Returned";
        public string? ReturnCondition { get; set; } = "Good";
        public string? Notes { get; set; }
    }
}
