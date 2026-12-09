
using SLib23T1080087.Models.DTOs;
using SLib23T1080087.Models.InputModels;

namespace SLib23T1080087.DataLayer.Interfaces
{
    /// <summary>
    /// Khai báo các thao tác dữ liệu dành riêng cho quản lý đầu sách.
    /// </summary>
    public interface IBookResponsitory
    {
        /// <summary>
        /// Tìm kiếm, lọc và phân trang danh sách đầu sách.
        /// </summary>
        Task<PagedResult<BookDTO>> SearchAsync(
            BookFilterInput filter);

        /// <summary>
        /// Lấy thông tin chi tiết một đầu sách.
        /// </summary>
        Task<BookDTO?> GetAsync(int bookId);

        /// <summary>
        /// Tìm đầu sách theo ISBN để kiểm tra trùng lặp.
        /// </summary>
        Task<BookDTO?> GetByIsbnAsync(string isbn, int? excludeBookId = null);

        /// <summary>
        /// Thêm đầu sách và các liên kết tác giả, thể loại.
        /// </summary>
        Task<int> AddAsync(BookInput input);

        /// <summary>
        /// Cập nhật thông tin đầu sách và các liên kết.
        /// </summary>
        Task<bool> UpdateAsync(BookInput input);

        /// <summary>
        /// Kiểm tra các liên kết trước khi xóa đầu sách.
        /// </summary>
        Task<BookDeleteInfo?> GetDeleteInfoAsync(int bookId);

        /// <summary>
        /// Xóa đầu sách và các liên kết tác giả, thể loại.
        /// </summary>
        Task<bool> DeleteAsync(int bookId);

        /// <summary>
        /// Cập nhật trực tiếp danh sách tác giả của đầu sách.
        /// </summary>
        Task UpdateAuthorsAsync(int bookId, IEnumerable<int> authorIds);

        /// <summary>
        /// Cập nhật trực tiếp danh sách thể loại của đầu sách.
        /// </summary>
        Task UpdateCategoriesAsync(int bookId, IEnumerable<int> categoryIds);
    }
}
