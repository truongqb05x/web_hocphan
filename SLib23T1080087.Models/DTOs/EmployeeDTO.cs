using SLib23T1080087.Models.Entities;

namespace SLib23T1080087.Models.DTOs
{
    public class EmployeeDTO : Employee
    {
        public List<string> Roles { get; set; } = new();
    }
}