namespace SLib23T1080087.Models.DTOs
{
    public class EmployeeDeleteInfo
    {
        public int EmployeeId { get; set; }

        public string FullName { get; set; } = string.Empty;

        public int LoanCount { get; set; }

        public bool CanDelete => LoanCount == 0;
    }
}