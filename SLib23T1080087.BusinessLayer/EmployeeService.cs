using Microsoft.AspNetCore.Identity;
using SLib23T1080087.DataLayer.Interfaces;
using SLib23T1080087.Models.Constants;
using SLib23T1080087.Models.DTOs;
using SLib23T1080087.Models.Entities;
using SLib23T1080087.Models.InputModels;

using System.Net.Mail;

namespace SLib23T1080087.BusinessLayer
{
    public class EmployeeService
    {
        private readonly IEmployeeResponsitory _employeeResponsitory;
        private readonly IPasswordHasher<Employee> _passwordHasher;

        public EmployeeService(
            IEmployeeResponsitory employeeResponsitory,
            IPasswordHasher<Employee> passwordHasher)
        {
            _employeeResponsitory = employeeResponsitory;
            _passwordHasher = passwordHasher;
        }

        private static readonly string[] ValidRoles =
         {
            Constant.EMPLOYEEROLE_ROLE_ADMIN,
            Constant.EMPLOYEEROLE_ROLE_EMPLOYEE
        };

        public EmployeeService(IEmployeeResponsitory employeeResponsitory)
        {
            _employeeResponsitory = employeeResponsitory;
        }

        public async Task<PagedResult<EmployeeDTO>> SearchAsync(
            EmployeeFilterInput filter)
        {
            filter.Page = filter.Page < 1 ? 1 : filter.Page;
            filter.PageSize = filter.PageSize < 1 ? 10 : filter.PageSize;
            filter.PageSize = Math.Min(filter.PageSize, 100);

            if (!string.IsNullOrWhiteSpace(filter.Role)
                && !ValidRoles.Contains(filter.Role.Trim()))
            {
                throw new Exception("Vai trò nhân viên không hợp lệ.");
            }

            return await _employeeResponsitory.SearchAsync(filter);
        }

        public async Task<EmployeeDTO?> GetAsync(int employeeId)
        {
            if (employeeId <= 0)
                throw new Exception("Mã nhân viên không hợp lệ.");

            return await _employeeResponsitory.GetAsync(employeeId);
        }

        private void Validate(EmployeeInput input)
        {
            if (string.IsNullOrWhiteSpace(input.FirstName))
                throw new Exception("Vui lòng nhập tên nhân viên.");

            if (input.FirstName.Trim().Length > 50)
                throw new Exception("Tên nhân viên không được vượt quá 50 ký tự.");

            if (string.IsNullOrWhiteSpace(input.LastName))
                throw new Exception("Vui lòng nhập họ nhân viên.");

            if (input.LastName.Trim().Length > 100)
                throw new Exception("Họ nhân viên không được vượt quá 100 ký tự.");

            if (string.IsNullOrWhiteSpace(input.Email))
                throw new Exception("Vui lòng nhập email.");

            if (input.Email.Trim().Length > 50)
                throw new Exception("Email không được vượt quá 50 ký tự.");

            try
            {
                var email = new MailAddress(input.Email.Trim());

                if (email.Address != input.Email.Trim())
                    throw new Exception("Email không hợp lệ.");
            }
            catch
            {
                throw new Exception("Email không hợp lệ.");
            }

            if (input.Phone?.Length > 50)
                throw new Exception("Số điện thoại không được vượt quá 50 ký tự.");

            if (input.Address?.Length > 255)
                throw new Exception("Địa chỉ không được vượt quá 255 ký tự.");

            if (input.DateOfBirth.HasValue &&
                input.DateOfBirth.Value.Date > DateTime.Today)
            {
                throw new Exception("Ngày sinh không được lớn hơn ngày hiện tại.");
            }

            if (input.Roles == null || input.Roles.Count == 0)
                throw new Exception("Vui lòng chọn ít nhất một vai trò.");

            input.Roles = input.Roles
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => x.Trim())
                .Distinct()
                .ToList();

            if (input.Roles.Count == 0 ||
                input.Roles.Any(x => !ValidRoles.Contains(x)))
            {
                throw new Exception("Vai trò nhân viên không hợp lệ.");
            }

            input.FirstName = input.FirstName.Trim();
            input.LastName = input.LastName.Trim();
            input.Email = input.Email.Trim();
            input.Phone = input.Phone?.Trim();
            input.Address = input.Address?.Trim();
        }

        public async Task<int> AddAsync(EmployeeInput input)
        {
            Validate(input);

            if (string.IsNullOrWhiteSpace(input.Password))
                throw new Exception("Vui lòng nhập mật khẩu.");

            if (input.Password.Length < 8)
                throw new Exception("Mật khẩu phải có ít nhất 8 ký tự.");

            if (input.Password.Length > 128)
                throw new Exception("Mật khẩu không được vượt quá 128 ký tự.");

            if (input.Password != input.ConfirmPassword)
                throw new Exception("Mật khẩu xác nhận không khớp.");

            input.EmployeeId = 0;

            // Tạo đối tượng Employee để PasswordHasher sử dụng.
            var employee = new Employee
            {
                Email = input.Email
            };

            // Băm mật khẩu trước khi lưu vào CSDL.
            string passwordHash = _passwordHasher.HashPassword(
                employee,
                input.Password
            );

            // Không truyền mật khẩu thô xuống Repository.
            input.Password = null;
            input.ConfirmPassword = null;

            return await _employeeResponsitory.AddAsync(
                input,
                passwordHash
            );
        }

        public async Task<bool> UpdateAsync(EmployeeInput input)
        {
            if (input.EmployeeId <= 0)
                throw new Exception("Mã nhân viên không hợp lệ.");

            var current = await _employeeResponsitory.GetAsync(input.EmployeeId);

            if (current == null)
                throw new Exception("Không tìm thấy nhân viên.");

            Validate(input);

            return await _employeeResponsitory.UpdateAsync(input);
        }

        public async Task<EmployeeDeleteInfo?> GetDeleteInfoAsync(int employeeId)
        {
            if (employeeId <= 0)
                throw new Exception("Mã nhân viên không hợp lệ.");

            return await _employeeResponsitory.GetDeleteInfoAsync(employeeId);
        }

        public async Task<bool> DeleteAsync(int employeeId)
        {
            var info = await GetDeleteInfoAsync(employeeId);

            if (info == null)
                throw new Exception("Không tìm thấy nhân viên.");

            if (!info.CanDelete)
            {
                throw new Exception(
                    "Không thể xóa nhân viên vì nhân viên đã được sử dụng trong lịch sử giao dịch mượn sách.");
            }

            return await _employeeResponsitory.DeleteAsync(employeeId);
        }
    }
}