using Microsoft.AspNetCore.Identity;
using SLib23T1080087.DataLayer.Interfaces;
using SLib23T1080087.Models.DTOs;
using SLib23T1080087.Models.Entities;
using SLib23T1080087.Models.InputModels;


namespace SLib23T1080087.BusinessLayer
{
    public class AccountService
    {
        private readonly IEmployeeResponsitory _employeeResponsitory;
        private readonly IPasswordHasher<Employee> _passwordHasher;

        public AccountService(
            IEmployeeResponsitory employeeResponsitory,
            IPasswordHasher<Employee> passwordHasher)
        {
            _employeeResponsitory = employeeResponsitory;
            _passwordHasher = passwordHasher;
        }

        public async Task<EmployeeLoginDTO?> LoginAsync(LoginInput input)
        {
            if (string.IsNullOrWhiteSpace(input.Email) ||
                string.IsNullOrWhiteSpace(input.Password))
            {
                return null;
            }

            var employee = await _employeeResponsitory
                .GetForLoginAsync(input.Email.Trim());

            if (employee == null || !employee.IsWorking)
                return null;

            if (string.IsNullOrWhiteSpace(employee.PasswordHash))
                return null;

            var employeeEntity = new Employee
            {
                EmployeeId = employee.EmployeeId,
                Email = employee.Email
            };

            var result = _passwordHasher.VerifyHashedPassword(
                employeeEntity,
                employee.PasswordHash,
                input.Password
            );

            if (result == PasswordVerificationResult.Failed)
                return null;

            return new EmployeeLoginDTO
            {
                EmployeeId = employee.EmployeeId,
                UserName = employee.Email,
                DisplayName = $"{employee.LastName} {employee.FirstName}",
                Email = employee.Email,
                Roles = employee.Roles
            };
        }
    }
}