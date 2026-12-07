
using SLib23T1080087.Models.DTOs;
using SLib23T1080087.Models.InputModels;

namespace SLib23T1080087.DataLayer.Interfaces
{
    public interface IBookCopyResponsitory
    {
        Task<PagedResult<BookCopyDTO>> SearchAsync(
            BookCopyFilterInput filter);

        Task<BookCopyDTO?> GetAsync(int bookCopyId);

        Task<int> AddAsync(BookCopyInput input);

        Task<bool> UpdateAsync(BookCopyInput input);

        Task<bool> BarcodeExistsAsync(
            string barcode,
            int? excludeBookCopyId = null);

        Task<BookCopyDeleteInfo?> GetDeleteInfoAsync(int bookCopyId);

        Task<bool> DeleteAsync(int bookCopyId);
    }
}
