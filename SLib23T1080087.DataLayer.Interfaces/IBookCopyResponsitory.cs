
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

        Task<int> GetNextBarcodeNumberAsync(string prefix);

        Task<List<string>> GetExistingBarcodesAsync(IEnumerable<string> barcodes);

        Task<int> AddBulkAsync(IEnumerable<BookCopyInput> copies);

        Task<bool> UpdateAsync(BookCopyInput input);

        Task<bool> BarcodeExistsAsync(
            string barcode,
            int? excludeBookCopyId = null);

        Task<BookCopyDeleteInfo?> GetDeleteInfoAsync(int bookCopyId);

        Task<bool> DeleteAsync(int bookCopyId);

        Task<int> BatchUpdateLocationAsync(IEnumerable<int> bookCopyIds, int? locationId);

        Task<int> BatchWithdrawAsync(IEnumerable<int> bookCopyIds, string reasonNote);
    }
}
