namespace SLib23T1080087.Models.DTOs
{
    public class EmployeeCredentialDTO
    {
        public int EmployeeId { get; set; }

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string? PasswordHash { get; set; }

        public bool IsWorking { get; set; }

        public List<string> Roles { get; set; } = new();
    }
}