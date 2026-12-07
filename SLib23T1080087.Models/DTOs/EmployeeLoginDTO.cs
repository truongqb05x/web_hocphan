namespace SLib23T1080087.Models.DTOs
{
    public class EmployeeLoginDTO
    {
        public int EmployeeId { get; set; }

        public string UserName { get; set; } = string.Empty;

        public string DisplayName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public List<string> Roles { get; set; } = new();
    }
}