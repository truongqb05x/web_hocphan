
using SLib23T1080087.DataLayer.Interfaces;
using SLib23T1080087.Models.DTOs;
using SLib23T1080087.Models.InputModels;

namespace SLib23T1080087.BusinessLayer
{
    public class BookCopyService
    {
        private readonly IBookCopyResponsitory _bookCopyResponsitory;
        private readonly BookService _bookService;

        private static readonly string[] ValidConditions =
        {
            "New", "Good", "Fair", "Damaged"
        };

        private static readonly string[] ValidStatuses =
        {
            "Available", "OnLoan", "Reserved", "Lost", "Withdrawn"
        };

        public BookCopyService(
            IBookCopyResponsitory bookCopyResponsitory,
            BookService bookService)
        {
            _bookCopyResponsitory = bookCopyResponsitory;
            _bookService = bookService;
        }

        /// <summary>
        /// Tìm kiếm và phân trang danh sách bản sao.
        /// </summary>
        public async Task<PagedResult<BookCopyDTO>> SearchAsync(
            BookCopyFilterInput filter)
        {
            if (filter == null)
                throw new Exception("Thông tin tìm kiếm không hợp lệ.");

            filter.Page = Math.Max(1, filter.Page);
            filter.PageSize = Math.Clamp(filter.PageSize, 1, 100);

            return await _bookCopyResponsitory.SearchAsync(filter);
        }

        /// <summary>
        /// Lấy thông tin chi tiết bản sao.
        /// </summary>
        public async Task<BookCopyDTO?> GetAsync(int bookCopyId)
        {
            if (bookCopyId <= 0)
                throw new Exception("Mã bản sao không hợp lệ.");

            return await _bookCopyResponsitory.GetAsync(bookCopyId);
        }

        /// <summary>
        /// Thêm bản sao sách.
        /// </summary>
        public async Task<int> AddAsync(BookCopyInput input)
        {
            if (input == null)
                throw new Exception("Thông tin bản sao không hợp lệ.");

            await ValidateBookCopyAsync(input);

            // Không được tự tạo bản sao ở trạng thái đang mượn.
            if (input.CopyStatus == "OnLoan")
            {
                throw new Exception(
                    "Không thể thêm bản sao với trạng thái đang được mượn.");
            }

            if (await _bookCopyResponsitory.BarcodeExistsAsync(input.Barcode))
            {
                throw new Exception("Mã vạch đã tồn tại.");
            }

            return await _bookCopyResponsitory.AddAsync(input);
        }

        /// <summary>
        /// Gợi ý số bắt đầu tiếp theo theo tiền tố mã vạch.
        /// </summary>
        public async Task<int> GetSuggestedStartNumberAsync(string prefix)
        {
            var normalizedPrefix = (prefix ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(normalizedPrefix))
                return 1;

            return await _bookCopyResponsitory.GetNextBarcodeNumberAsync(normalizedPrefix);
        }

        /// <summary>
        /// Thêm hàng loạt bản sao sách với mã vạch tăng dần.
        /// </summary>
        public async Task<(int Count, string FirstBarcode, string LastBarcode)> AddBulkAsync(
            BookCopyBulkInput input)
        {
            if (input == null)
                throw new Exception("Thông tin bản sao không hợp lệ.");

            if (input.Quantity < 1 || input.Quantity > 500)
                throw new Exception("Số lượng bản sao mỗi lần thêm phải từ 1 đến 500.");

            input.BarcodePrefix = input.BarcodePrefix?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(input.BarcodePrefix))
                throw new Exception("Tiền tố mã vạch không được để trống.");

            if (input.StartNumber < 1)
                throw new Exception("Số bắt đầu phải lớn hơn hoặc bằng 1.");

            if (input.NumberPadding < 1 || input.NumberPadding > 12)
                throw new Exception("Độ dài phần số phải từ 1 đến 12 chữ số.");

            if (input.CopyStatus == "OnLoan")
            {
                throw new Exception(
                    "Không thể thêm bản sao với trạng thái đang được mượn.");
            }

            await ValidateCommonFieldsAsync(
                input.BookId,
                input.LocationId,
                input.AcquisitionPrice,
                input.CopyCondition,
                input.CopyStatus,
                input.Notes);

            var copies = new List<BookCopyInput>(input.Quantity);
            var barcodes = new List<string>(input.Quantity);

            for (int i = 0; i < input.Quantity; i++)
            {
                int number = input.StartNumber + i;
                string barcode = $"{input.BarcodePrefix}{number.ToString().PadLeft(input.NumberPadding, '0')}";

                if (barcode.Length > 50)
                    throw new Exception($"Mã vạch \"{barcode}\" vượt quá 50 ký tự.");

                barcodes.Add(barcode);
                copies.Add(new BookCopyInput
                {
                    BookId = input.BookId,
                    Barcode = barcode,
                    LocationId = input.LocationId,
                    AcquisitionDate = input.AcquisitionDate,
                    AcquisitionPrice = input.AcquisitionPrice,
                    CopyCondition = input.CopyCondition,
                    CopyStatus = input.CopyStatus,
                    Notes = input.Notes
                });
            }

            var existingBarcodes = await _bookCopyResponsitory.GetExistingBarcodesAsync(barcodes);
            if (existingBarcodes.Count > 0)
            {
                var sample = string.Join(", ", existingBarcodes.Take(5));
                var more = existingBarcodes.Count > 5 ? $" (và {existingBarcodes.Count - 5} mã khác)" : string.Empty;
                throw new Exception($"Các mã vạch sau đã tồn tại trong CSDL: {sample}{more}. Vui lòng đổi tiền tố hoặc số bắt đầu.");
            }

            int inserted = await _bookCopyResponsitory.AddBulkAsync(copies);
            return (inserted, barcodes[0], barcodes[^1]);
        }

        /// <summary>
        /// Cập nhật thông tin bản sao.
        /// </summary>
        public async Task<bool> UpdateAsync(BookCopyInput input)
        {
            if (input == null)
                throw new Exception("Thông tin bản sao không hợp lệ.");

            if (input.BookCopyId <= 0)
                throw new Exception("Mã bản sao không hợp lệ.");

            var current = await _bookCopyResponsitory.GetAsync(
                input.BookCopyId);

            if (current == null)
                throw new Exception("Không tìm thấy bản sao sách.");

            await ValidateBookCopyAsync(input);

            if (await _bookCopyResponsitory.BarcodeExistsAsync(
                input.Barcode, input.BookCopyId))
            {
                throw new Exception("Mã vạch đã được sử dụng bởi bản sao khác.");
            }

            // Trạng thái OnLoan do nghiệp vụ mượn/trả sách quản lý.
            if (current.CopyStatus == "OnLoan"
                && input.CopyStatus != "OnLoan")
            {
                throw new Exception(
                    "Bản sao đang được mượn. Không thể thay đổi trạng thái tại đây.");
            }

            if (current.CopyStatus != "OnLoan"
                && input.CopyStatus == "OnLoan")
            {
                throw new Exception(
                    "Không thể tự chuyển bản sao sang trạng thái đang được mượn. " +
                    "Hãy thực hiện qua chức năng mượn sách.");
            }

            if ((input.CopyCondition == "Damaged" || input.CopyStatus is "Lost" or "Withdrawn") &&
                string.IsNullOrWhiteSpace(input.Notes))
            {
                throw new Exception(
                    "Vui lòng nhập ghi chú lý do khi đánh dấu bản sao hư hỏng, mất hoặc ngừng lưu thông.");
            }

            return await _bookCopyResponsitory.UpdateAsync(input);
        }

        /// <summary>
        /// Chuyển vị trí lưu trữ hàng loạt cho nhiều bản sao.
        /// </summary>
        public async Task<int> BatchUpdateLocationAsync(IEnumerable<int> bookCopyIds, int? locationId)
        {
            var ids = (bookCopyIds ?? Enumerable.Empty<int>()).Where(id => id > 0).Distinct().ToList();
            if (ids.Count == 0)
                throw new Exception("Vui lòng chọn ít nhất một bản sao.");

            if (locationId.HasValue && locationId <= 0)
                throw new Exception("Vị trí lưu trữ không hợp lệ.");

            return await _bookCopyResponsitory.BatchUpdateLocationAsync(ids, locationId);
        }

        /// <summary>
        /// Thanh lý (ngừng lưu thông) hàng loạt bản sao không ở trạng thái đang mượn.
        /// </summary>
        public async Task<int> BatchWithdrawAsync(IEnumerable<int> bookCopyIds, string? reasonNote)
        {
            var ids = (bookCopyIds ?? Enumerable.Empty<int>()).Where(id => id > 0).Distinct().ToList();
            if (ids.Count == 0)
                throw new Exception("Vui lòng chọn ít nhất một bản sao.");

            var trimmedNote = reasonNote?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(trimmedNote))
                throw new Exception("Vui lòng nhập lý do thanh lý / ngừng lưu thông.");

            if (trimmedNote.Length > 300)
                throw new Exception("Lý do thanh lý không được vượt quá 300 ký tự.");

            return await _bookCopyResponsitory.BatchWithdrawAsync(ids, trimmedNote);
        }

        /// <summary>
        /// Lấy thông tin trước khi xóa bản sao.
        /// </summary>
        public async Task<BookCopyDeleteInfo?> GetDeleteInfoAsync(
            int bookCopyId)
        {
            if (bookCopyId <= 0)
                throw new Exception("Mã bản sao không hợp lệ.");

            return await _bookCopyResponsitory.GetDeleteInfoAsync(bookCopyId);
        }

        /// <summary>
        /// Xóa bản sao nếu chưa có lịch sử mượn.
        /// </summary>
        public async Task<bool> DeleteAsync(int bookCopyId)
        {
            if (bookCopyId <= 0)
                throw new Exception("Mã bản sao không hợp lệ.");

            var info = await _bookCopyResponsitory.GetDeleteInfoAsync(
                bookCopyId);

            if (info == null)
                throw new Exception("Không tìm thấy bản sao sách.");

            if (info.ActiveLoanCount > 0)
            {
                throw new Exception(
                    "Bản sao đang được mượn, không thể xóa.");
            }

            if (info.LoanItemCount > 0)
            {
                throw new Exception(
                    "Bản sao đã có lịch sử mượn. Không thể xóa để bảo toàn lịch sử.");
            }

            return await _bookCopyResponsitory.DeleteAsync(bookCopyId);
        }

        /// <summary>
        /// Kiểm tra dữ liệu đầu vào của bản sao.
        /// </summary>
        private async Task ValidateBookCopyAsync(BookCopyInput input)
        {
            input.Barcode = input.Barcode?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(input.Barcode))
                throw new Exception("Mã vạch không được để trống.");

            if (input.Barcode.Length > 50)
                throw new Exception("Mã vạch không được vượt quá 50 ký tự.");

            await ValidateCommonFieldsAsync(
                input.BookId,
                input.LocationId,
                input.AcquisitionPrice,
                input.CopyCondition,
                input.CopyStatus,
                input.Notes);
        }

        private async Task ValidateCommonFieldsAsync(
            int bookId,
            int? locationId,
            decimal? acquisitionPrice,
            string copyCondition,
            string copyStatus,
            string? notes)
        {
            if (bookId <= 0)
                throw new Exception("Vui lòng chọn đầu sách.");

            var book = await _bookService.GetAsync(bookId);

            if (book == null)
                throw new Exception("Đầu sách được chọn không tồn tại.");

            if (locationId.HasValue && locationId.Value <= 0)
                throw new Exception("Vị trí lưu trữ không hợp lệ.");

            if (acquisitionPrice.HasValue && acquisitionPrice.Value < 0)
            {
                throw new Exception("Giá nhập không được nhỏ hơn 0.");
            }

            if (!ValidConditions.Contains(copyCondition))
            {
                throw new Exception("Tình trạng vật lý không hợp lệ.");
            }

            if (!ValidStatuses.Contains(copyStatus))
            {
                throw new Exception("Trạng thái bản sao không hợp lệ.");
            }

            if (notes?.Length > 500)
                throw new Exception("Ghi chú không được vượt quá 500 ký tự.");
        }
    }
}
