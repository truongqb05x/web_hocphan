using SLib23T1080087.DataLayer.Interfaces;
using SLib23T1080087.Models.DTOs;
using SLib23T1080087.Models.InputModels;

namespace SLib23T1080087.BusinessLayer
{
    /// <summary>
    /// Xử lý nghiệp vụ mượn, gia hạn, hủy phiếu mượn và trả sách.
    /// </summary>
    public class LoanService
    {
        private readonly ILoanResponsitory _loanResponsitory;
        private readonly IBookCopyResponsitory _bookCopyResponsitory;
        private readonly IBookResponsitory _bookResponsitory;

        private static readonly HashSet<string> ValidReturnConditions = new(StringComparer.OrdinalIgnoreCase)
        {
            "New", "Good", "Fair", "Damaged"
        };

        public LoanService(
            ILoanResponsitory loanResponsitory,
            IBookCopyResponsitory bookCopyResponsitory,
            IBookResponsitory bookResponsitory)
        {
            _loanResponsitory = loanResponsitory;
            _bookCopyResponsitory = bookCopyResponsitory;
            _bookResponsitory = bookResponsitory;
        }

        public async Task<PagedResult<LoanDTO>> SearchLoansAsync(LoanFilterInput filter)
        {
            filter ??= new LoanFilterInput();
            filter.Page = Math.Max(1, filter.Page);
            filter.PageSize = Math.Clamp(filter.PageSize, 1, 100);
            return await _loanResponsitory.SearchLoansAsync(filter);
        }

        public async Task<LoanDetailDTO?> GetLoanDetailAsync(int loanId)
        {
            if (loanId <= 0)
                throw new Exception("Mã phiếu mượn không hợp lệ.");

            return await _loanResponsitory.GetLoanDetailAsync(loanId);
        }

        public async Task<BorrowMemberSummaryDTO?> GetMemberBorrowSummaryAsync(int memberId)
        {
            if (memberId <= 0)
                return null;

            return await _loanResponsitory.GetMemberBorrowSummaryAsync(memberId);
        }

        public async Task<BorrowMemberSummaryDTO?> GetMemberBorrowSummaryByCodeAsync(string? memberCode)
        {
            if (string.IsNullOrWhiteSpace(memberCode))
                return null;

            return await _loanResponsitory.GetMemberBorrowSummaryByCodeAsync(memberCode);
        }

        public async Task<PagedResult<LoanItemDTO>> GetBorrowedItemsAsync(
            string? keyword,
            int? memberId,
            bool onlyOverdue,
            int page = 1,
            int pageSize = 10)
        {
            page = Math.Max(1, page);
            pageSize = Math.Clamp(pageSize, 1, 100);
            return await _loanResponsitory.GetBorrowedItemsAsync(keyword, memberId, onlyOverdue, page, pageSize);
        }

        public async Task<LoanItemDTO?> GetBorrowedItemByBarcodeAsync(string? barcode)
        {
            if (string.IsNullOrWhiteSpace(barcode))
                return null;

            return await _loanResponsitory.GetBorrowedItemByBarcodeAsync(barcode);
        }

        public async Task<(int LoanId, string LoanCode)> CreateLoanAsync(BorrowCreateInput input)
        {
            if (input == null)
                throw new Exception("Thông tin phiếu mượn không hợp lệ.");

            if (input.MemberId <= 0)
                throw new Exception("Vui lòng chọn độc giả mượn sách.");

            var copyIds = (input.BookCopyIds ?? new List<int>())
                .Where(id => id > 0)
                .Distinct()
                .ToList();

            if (copyIds.Count == 0)
                throw new Exception("Vui lòng chọn hoặc quét ít nhất một bản sao sách để mượn.");

            var member = await _loanResponsitory.GetMemberBorrowSummaryAsync(input.MemberId);
            if (member == null)
                throw new Exception("Độc giả không tồn tại.");

            if (!member.CanBorrow)
                throw new Exception(member.BlockReason ?? "Độc giả không đủ điều kiện mượn sách.");

            if (copyIds.Count > member.RemainingQuota)
            {
                throw new Exception(
                    $"Độc giả \"{member.FullName}\" chỉ được mượn thêm tối đa {member.RemainingQuota} cuốn " +
                    $"(đang mượn {member.ActiveBorrowedCount}/{member.MaxActiveLoans}).");
            }

            foreach (var copyId in copyIds)
            {
                var copy = await _bookCopyResponsitory.GetAsync(copyId);
                if (copy == null)
                    throw new Exception($"Bản sao #{copyId} không tồn tại.");

                if (copy.CopyStatus != "Available")
                {
                    throw new Exception(
                        $"Bản sao \"{copy.Barcode}\" ({copy.BookTitle}) hiện không ở trạng thái có sẵn.");
                }

                if (copy.CopyCondition == "Damaged")
                {
                    throw new Exception(
                        $"Bản sao \"{copy.Barcode}\" ({copy.BookTitle}) đang bị hư hỏng, không thể cho mượn.");
                }

                var book = await _bookResponsitory.GetAsync(copy.BookId);
                if (book == null || !book.IsActive)
                {
                    throw new Exception(
                        $"Đầu sách \"{copy.BookTitle}\" đã ngừng sử dụng, không thể cho mượn.");
                }
            }

            var maxDays = Math.Max(1, member.LoanPeriodDays);
            var loanDays = input.LoanPeriodDays ?? maxDays;
            if (loanDays < 1 || loanDays > maxDays)
            {
                throw new Exception($"Số ngày mượn phải từ 1 đến {maxDays} ngày theo loại thẻ \"{member.MemberTypeName}\".");
            }

            var dueAt = DateTime.Now.AddDays(loanDays);
            var notes = string.IsNullOrWhiteSpace(input.Notes) ? null : input.Notes.Trim();
            if (notes?.Length > 500)
                throw new Exception("Ghi chú phiếu mượn không được vượt quá 500 ký tự.");

            return await _loanResponsitory.CreateLoanAsync(
                input.MemberId,
                input.EmployeeId,
                dueAt,
                notes,
                copyIds);
        }

        public async Task<int> ReturnItemsAsync(IEnumerable<ReturnItemInput> items)
        {
            var list = (items ?? Enumerable.Empty<ReturnItemInput>())
                .Where(x => x.LoanItemId > 0)
                .ToList();

            if (list.Count == 0)
                throw new Exception("Vui lòng chọn ít nhất một bản sao cần xử lý trả.");

            foreach (var item in list)
            {
                item.ItemStatus = (item.ItemStatus ?? string.Empty).Trim();
                if (item.ItemStatus != "Returned" && item.ItemStatus != "Lost")
                    throw new Exception("Trạng thái trả sách không hợp lệ.");

                item.Notes = string.IsNullOrWhiteSpace(item.Notes) ? null : item.Notes.Trim();
                if (item.Notes?.Length > 500)
                    throw new Exception("Ghi chú trả sách không được vượt quá 500 ký tự.");

                if (item.ItemStatus == "Returned")
                {
                    item.ReturnCondition = (item.ReturnCondition ?? string.Empty).Trim();
                    if (!ValidReturnConditions.Contains(item.ReturnCondition))
                        throw new Exception("Vui lòng chọn tình trạng bản sao khi trả.");

                    if (item.ReturnCondition == "Damaged" && string.IsNullOrWhiteSpace(item.Notes))
                        throw new Exception("Vui lòng nhập ghi chú mô tả hư hỏng khi sách trả về bị hư hỏng.");
                }
                else
                {
                    item.ReturnCondition = null;
                    if (string.IsNullOrWhiteSpace(item.Notes))
                        throw new Exception("Vui lòng nhập ghi chú lý do / xử lý bồi thường khi báo mất sách.");
                }
            }

            var processed = await _loanResponsitory.ReturnItemsAsync(list);
            if (processed == 0)
                throw new Exception("Không có bản sao nào ở trạng thái đang mượn để xử lý trả.");

            return processed;
        }

        public async Task RenewLoanItemAsync(int loanItemId)
        {
            if (loanItemId <= 0)
                throw new Exception("Mã chi tiết phiếu mượn không hợp lệ.");

            var item = await _loanResponsitory.GetLoanItemAsync(loanItemId);
            if (item == null)
                throw new Exception("Không tìm thấy chi tiết phiếu mượn.");

            if (item.ItemStatus != "Borrowed")
                throw new Exception("Chỉ có thể gia hạn bản sao đang ở trạng thái mượn.");

            if (item.DueAt < DateTime.Now)
                throw new Exception("Bản sao đã quá hạn trả, không thể gia hạn.");

            var member = await _loanResponsitory.GetMemberBorrowSummaryAsync(item.MemberId);
            if (member == null || !string.Equals(member.MemberStatus, "Active", StringComparison.OrdinalIgnoreCase) || member.IsExpired)
                throw new Exception("Thẻ độc giả không còn hiệu lực để gia hạn.");

            if (member.MaxRenewals <= 0)
                throw new Exception($"Loại độc giả \"{member.MemberTypeName}\" không hỗ trợ gia hạn.");

            var currentRenewals = CountRenewals(item.Notes);
            if (currentRenewals >= member.MaxRenewals)
                throw new Exception($"Bản sao \"{item.Barcode}\" đã đạt giới hạn {member.MaxRenewals} lần gia hạn.");

            var additionalDays = Math.Max(1, member.LoanPeriodDays);
            var renewalNote = $"Gia hạn lần {currentRenewals + 1} (+{additionalDays} ngày vào {DateTime.Now:dd/MM/yyyy})";

            var ok = await _loanResponsitory.RenewLoanItemAsync(loanItemId, additionalDays, renewalNote);
            if (!ok)
                throw new Exception("Không thể gia hạn bản sao này.");
        }

        public async Task CancelLoanAsync(int loanId, string? reason)
        {
            if (loanId <= 0)
                throw new Exception("Mã phiếu mượn không hợp lệ.");

            var trimmedReason = reason?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(trimmedReason))
                throw new Exception("Vui lòng nhập lý do hủy phiếu mượn.");

            if (trimmedReason.Length > 300)
                throw new Exception("Lý do hủy phiếu mượn không được vượt quá 300 ký tự.");

            var ok = await _loanResponsitory.CancelLoanAsync(loanId, trimmedReason);
            if (!ok)
                throw new Exception("Không thể hủy phiếu mượn (phiếu không tồn tại hoặc không còn ở trạng thái đang mượn).");
        }

        private static int CountRenewals(string? notes)
        {
            if (string.IsNullOrWhiteSpace(notes))
                return 0;

            var count = 0;
            var index = 0;
            while ((index = notes.IndexOf("Gia hạn lần", index, StringComparison.OrdinalIgnoreCase)) >= 0)
            {
                count++;
                index += "Gia hạn lần".Length;
            }
            return count;
        }
    }
}
