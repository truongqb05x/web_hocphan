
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

            return await _bookCopyResponsitory.UpdateAsync(input);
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

            if (input.BookId <= 0)
                throw new Exception("Vui lòng chọn đầu sách.");

            var book = await _bookService.GetAsync(input.BookId);

            if (book == null)
                throw new Exception("Đầu sách được chọn không tồn tại.");

            if (input.LocationId.HasValue && input.LocationId.Value <= 0)
                throw new Exception("Vị trí lưu trữ không hợp lệ.");

            if (input.AcquisitionPrice.HasValue
                && input.AcquisitionPrice.Value < 0)
            {
                throw new Exception("Giá nhập không được nhỏ hơn 0.");
            }

            if (!ValidConditions.Contains(input.CopyCondition))
            {
                throw new Exception("Tình trạng vật lý không hợp lệ.");
            }

            if (!ValidStatuses.Contains(input.CopyStatus))
            {
                throw new Exception("Trạng thái bản sao không hợp lệ.");
            }

            if (input.Notes?.Length > 500)
                throw new Exception("Ghi chú không được vượt quá 500 ký tự.");
        }
    }
}
