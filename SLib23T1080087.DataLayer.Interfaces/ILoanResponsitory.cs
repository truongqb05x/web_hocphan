using SLib23T1080087.Models.DTOs;
using SLib23T1080087.Models.InputModels;

namespace SLib23T1080087.DataLayer.Interfaces
{
    /// <summary>
    /// Khai báo các thao tác dữ liệu cho nghiệp vụ mượn và trả sách.
    /// </summary>
    public interface ILoanResponsitory
    {
        Task<PagedResult<LoanDTO>> SearchLoansAsync(LoanFilterInput filter);

        Task<LoanDetailDTO?> GetLoanDetailAsync(int loanId);

        Task<BorrowMemberSummaryDTO?> GetMemberBorrowSummaryAsync(int memberId);

        Task<BorrowMemberSummaryDTO?> GetMemberBorrowSummaryByCodeAsync(string memberCode);

        Task<PagedResult<LoanItemDTO>> GetBorrowedItemsAsync(
            string? keyword,
            int? memberId,
            bool onlyOverdue,
            int page,
            int pageSize);

        Task<LoanItemDTO?> GetBorrowedItemByBarcodeAsync(string barcode);

        Task<LoanItemDTO?> GetLoanItemAsync(int loanItemId);

        Task<(int LoanId, string LoanCode)> CreateLoanAsync(
            int memberId,
            int? employeeId,
            DateTime dueAt,
            string? notes,
            IEnumerable<int> bookCopyIds);

        Task<int> ReturnItemsAsync(IEnumerable<ReturnItemInput> items);

        Task<bool> RenewLoanItemAsync(int loanItemId, int additionalDays, string renewalNote);

        Task<bool> CancelLoanAsync(int loanId, string reason);
    }
}
