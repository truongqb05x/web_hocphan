using System.ComponentModel.DataAnnotations;
using SLib23T1080087.Models.Entities;

namespace SLib23T1080087.Models.InputModels
{
    public class EmployeeInput : Employee
    {
        public List<string> Roles { get; set; } = new();

        // Chỉ dùng khi tạo nhân viên.
        public string? Password { get; set; }

        public string? ConfirmPassword { get; set; }
    }
}