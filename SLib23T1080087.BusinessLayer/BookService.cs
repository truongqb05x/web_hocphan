
using SLib23T1080087.DataLayer.Interfaces;
using SLib23T1080087.Models.DTOs;
using SLib23T1080087.Models.InputModels;

namespace SLib23T1080087.BusinessLayer
{
    /// <summary>
    /// Xử lý nghiệp vụ quản lý đầu sách.
    /// </summary>
    public class BookService
    {
        private readonly IBookResponsitory _bookResponsitory;
        private readonly IBookCopyResponsitory _bookCopyResponsitory;

        public BookService(
            IBookResponsitory bookResponsitory,
            IBookCopyResponsitory bookCopyResponsitory)
        {
            _bookResponsitory = bookResponsitory;
            _bookCopyResponsitory = bookCopyResponsitory;
        }

        public async Task<PagedResult<BookDTO>> SearchAsync(
            BookFilterInput filter)
        {
            if (filter == null)
                throw new Exception("Thông tin tìm kiếm không hợp lệ.");

            filter.Page = Math.Max(1, filter.Page);
            filter.PageSize = Math.Clamp(filter.PageSize, 1, 100);

            return await _bookResponsitory.SearchAsync(filter);
        }

        public async Task<BookDTO?> GetAsync(int bookId)
        {
            if (bookId <= 0)
                throw new Exception("Mã đầu sách không hợp lệ.");

            return await _bookResponsitory.GetAsync(bookId);
        }

        public async Task<BookDetailDTO?> GetDetailAsync(int bookId)
        {
            if (bookId <= 0)
                throw new Exception("Mã đầu sách không hợp lệ.");

            var book = await _bookResponsitory.GetAsync(bookId);
            if (book == null)
                return null;

            var copiesResult = await _bookCopyResponsitory.SearchAsync(new BookCopyFilterInput
            {
                BookId = bookId,
                Page = 1,
                PageSize = 100
            });

            return new BookDetailDTO
            {
                Book = book,
                Copies = copiesResult.Items.ToList()
            };
        }

        public async Task<BookDTO?> FindByIsbnAsync(string? isbn, int? excludeBookId = null)
        {
            var trimmed = isbn?.Trim();
            if (string.IsNullOrWhiteSpace(trimmed))
                return null;

            return await _bookResponsitory.GetByIsbnAsync(trimmed, excludeBookId);
        }

        public async Task<int> AddAsync(BookInput input)
        {
            ValidateBook(input);

            if (!string.IsNullOrWhiteSpace(input.ISBN))
            {
                var duplicate = await _bookResponsitory.GetByIsbnAsync(input.ISBN);
                if (duplicate != null)
                {
                    throw new Exception(
                        $"ISBN \"{input.ISBN}\" đã tồn tại ở đầu sách \"{duplicate.Title}\" (#{duplicate.BookId}).");
                }
            }

            return await _bookResponsitory.AddAsync(input);
        }

        public async Task<bool> UpdateAsync(BookInput input)
        {
            ValidateBook(input);

            if (input.BookId <= 0)
                throw new Exception("Mã đầu sách không hợp lệ.");

            var existingBook = await _bookResponsitory.GetAsync(
                input.BookId);

            if (existingBook == null)
                throw new Exception("Đầu sách không tồn tại.");

            if (!string.IsNullOrWhiteSpace(input.ISBN))
            {
                var duplicate = await _bookResponsitory.GetByIsbnAsync(input.ISBN, input.BookId);
                if (duplicate != null)
                {
                    throw new Exception(
                        $"ISBN \"{input.ISBN}\" đã tồn tại ở đầu sách \"{duplicate.Title}\" (#{duplicate.BookId}).");
                }
            }

            return await _bookResponsitory.UpdateAsync(input);
        }

        public async Task UpdateAuthorsAsync(int bookId, IEnumerable<int> authorIds)
        {
            if (bookId <= 0)
                throw new Exception("Mã đầu sách không hợp lệ.");

            var ids = (authorIds ?? Enumerable.Empty<int>()).Distinct().ToList();
            if (ids.Any(x => x <= 0))
                throw new Exception("Danh sách tác giả không hợp lệ.");

            var existingBook = await _bookResponsitory.GetAsync(bookId);
            if (existingBook == null)
                throw new Exception("Đầu sách không tồn tại.");

            await _bookResponsitory.UpdateAuthorsAsync(bookId, ids);
        }

        public async Task UpdateCategoriesAsync(int bookId, IEnumerable<int> categoryIds)
        {
            if (bookId <= 0)
                throw new Exception("Mã đầu sách không hợp lệ.");

            var ids = (categoryIds ?? Enumerable.Empty<int>()).Distinct().ToList();
            if (ids.Any(x => x <= 0))
                throw new Exception("Danh sách thể loại không hợp lệ.");

            var existingBook = await _bookResponsitory.GetAsync(bookId);
            if (existingBook == null)
                throw new Exception("Đầu sách không tồn tại.");

            await _bookResponsitory.UpdateCategoriesAsync(bookId, ids);
        }

        public async Task<BookDeleteInfo?> GetDeleteInfoAsync(int bookId)
        {
            if (bookId <= 0)
                throw new Exception("Mã đầu sách không hợp lệ.");

            return await _bookResponsitory.GetDeleteInfoAsync(bookId);
        }

        public async Task<bool> DeleteAsync(
            int bookId,
            bool confirmRelations)
        {
            var info = await GetDeleteInfoAsync(bookId);

            if (info == null)
                throw new Exception("Đầu sách không tồn tại.");

            if (!info.CanDelete)
            {
                throw new Exception(
                    $"Không thể xóa đầu sách \"{info.Title}\" vì đang có " +
                    $"{info.CopyCount} bản sao trong thư viện. " +
                    "Hãy xử lý các bản sao trước.");
            }

            if (info.HasRelations && !confirmRelations)
            {
                throw new Exception(
                    "Đầu sách đang có liên kết tác giả hoặc thể loại. " +
                    "Bạn cần xác nhận trước khi xóa.");
            }

            return await _bookResponsitory.DeleteAsync(bookId);
        }

        private static void ValidateBook(BookInput input)
        {
            if (input == null)
                throw new Exception("Thông tin đầu sách không hợp lệ.");

            input.Title = input.Title?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(input.Title))
                throw new Exception("Nhan đề chính không được để trống.");

            if (input.Title.Length > 300)
                throw new Exception("Nhan đề chính không được vượt quá 300 ký tự.");

            input.ISBN = string.IsNullOrWhiteSpace(input.ISBN)
                ? null
                : input.ISBN.Trim();

            if (input.ISBN?.Length > 20)
                throw new Exception("ISBN không được vượt quá 20 ký tự.");

            input.Subtitle = string.IsNullOrWhiteSpace(input.Subtitle)
                ? null
                : input.Subtitle.Trim();

            if (input.Subtitle?.Length > 300)
                throw new Exception("Nhan đề phụ không được vượt quá 300 ký tự.");

            input.Edition = string.IsNullOrWhiteSpace(input.Edition)
                ? null
                : input.Edition.Trim();

            if (input.Edition?.Length > 50)
                throw new Exception("Lần xuất bản không được vượt quá 50 ký tự.");

            if (input.PublicationYear.HasValue &&
                (input.PublicationYear < 1000 ||
                 input.PublicationYear > 9999))
            {
                throw new Exception("Năm xuất bản phải nằm trong khoảng 1000–9999.");
            }

            if (input.PageCount.HasValue && input.PageCount <= 0)
                throw new Exception("Số trang phải lớn hơn 0.");

            input.CoverImagePath = string.IsNullOrWhiteSpace(input.CoverImagePath)
                ? null
                : input.CoverImagePath.Trim();

            if (input.CoverImagePath?.Length > 500)
                throw new Exception("Đường dẫn ảnh bìa không được vượt quá 500 ký tự.");

            if (input.CategoryIds.Any(x => x <= 0))
                throw new Exception("Danh sách thể loại không hợp lệ.");

            if (input.AuthorIds.Any(x => x <= 0))
                throw new Exception("Danh sách tác giả không hợp lệ.");

            input.CategoryIds = input.CategoryIds
                .Distinct()
                .ToList();

            input.AuthorIds = input.AuthorIds
                .Distinct()
                .ToList();
        }
    }
}
