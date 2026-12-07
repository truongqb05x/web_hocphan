using SLib23T1080087.Models.DTOs;
using SLib23T1080087.Models.InputModels;

namespace SLib23T1080087.DataLayer.Interfaces
{
    public interface IEmployeeResponsitory
    {
        Task<PagedResult<EmployeeDTO>> SearchAsync(EmployeeFilterInput filter);

        Task<EmployeeDTO?> GetAsync(int employeeId);

        Task<int> AddAsync(EmployeeInput input, string passwordHash);

        Task<bool> UpdateAsync(EmployeeInput input);

        Task<EmployeeDeleteInfo?> GetDeleteInfoAsync(int employeeId);

        Task<bool> DeleteAsync(int employeeId);
        Task<EmployeeCredentialDTO?> GetForLoginAsync(string email);

    }
}