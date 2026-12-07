using SLib23T1080087.Models.DTOs;
using SLib23T1080087.Models.Entities;
using SLib23T1080087.Models.InputModels;

namespace SLib23T1080087.DataLayer.Interfaces
{
    public interface IMemberResponsitory
    {
        // Tìm kiếm, lọc và phân trang độc giả
        Task<PagedResult<MemberDTO>> SearchAsync(
            MemberFilterInput filter);

        // Lấy thông tin chi tiết độc giả
        Task<MemberDTO?> GetAsync(int memberId);

        // Thêm độc giả
        Task<int> AddAsync(Member member);

        // Cập nhật thông tin cơ bản
        Task<bool> UpdateInfoAsync(Member member);

        // Khóa hoặc mở khóa độc giả
        Task<bool> UpdateStatusAsync(
            int memberId,
            string memberStatus);

        // Gia hạn thẻ
        Task<bool> RenewCardAsync(
            int memberId,
            DateTime newExpiredAt);

        // Kiểm tra độc giả đang được sử dụng
        Task<bool> InUseAsync(int memberId);

        // Xóa độc giả
        Task<bool> DeleteAsync(int memberId);
    }
}