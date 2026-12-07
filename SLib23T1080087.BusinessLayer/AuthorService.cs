using SLib23T1080087.DataLayer.Interfaces;
using SLib23T1080087.Models.Entities;

namespace SLib23T1080087.BusinessLayer
{
    public class AuthorService
    {
        private readonly IAuthorResponsitory _authorResponsitory;

        public AuthorService(IAuthorResponsitory authorResponsitory)
        {
            _authorResponsitory = authorResponsitory
                ?? throw new Exception("AuthorResponsitory không được null.");
        }

        // 1. Lấy danh sách Author
        public async Task<IEnumerable<Author>> ListAsync()
        {
            return await _authorResponsitory.ListAsync();
        }

        // 2. Lấy Author theo ID
        public async Task<Author> GetAsync(int id)
        {
            if (id <= 0)
                throw new Exception("AuthorId phải lớn hơn 0.");

            var author = await _authorResponsitory.GetAsync(id);

            if (author == null)
                throw new Exception($"Không tìm thấy Author có ID = {id}.");

            return author;
        }

        // 3. Thêm Author
        public async Task<bool> AddAsync(Author author)
        {
            ValidateAuthor(author);

            bool result = await _authorResponsitory.AddAsync(author);

            if (!result)
                throw new Exception("Thêm Author thất bại.");

            return true;
        }

        // 4. Cập nhật Author
        public async Task<bool> UpdateAsync(Author author)
        {
            ValidateAuthor(author);

            if (author.AuthorId <= 0)
                throw new Exception("AuthorId phải lớn hơn 0.");

            // Kiểm tra Author có tồn tại không
            await GetAsync(author.AuthorId);

            bool result = await _authorResponsitory.UpdateAsync(author);

            if (!result)
                throw new Exception("Cập nhật Author thất bại.");

            return true;
        }

        // 5. Xóa Author
        public async Task<bool> DeleteAsync(int id)
        {
            if (id <= 0)
                throw new Exception("AuthorId phải lớn hơn 0.");

            // Kiểm tra Author có tồn tại không
            await GetAsync(id);

            // Không cho xóa Author đang được sách sử dụng
            bool inUse = await _authorResponsitory.InUseAsync(id);

            if (inUse)
            {
                throw new Exception(
                    "Không thể xóa Author vì tác giả đang được sử dụng trong dữ liệu sách.");
            }

            bool result = await _authorResponsitory.DeleteAsync(id);

            if (!result)
                throw new Exception("Xóa Author thất bại.");

            return true;
        }

        // 6. Kiểm tra Author có đang được sử dụng không
        public async Task<bool> InUseAsync(int id)
        {
            if (id <= 0)
                throw new Exception("AuthorId phải lớn hơn 0.");

            // Đảm bảo Author tồn tại
            await GetAsync(id);

            return await _authorResponsitory.InUseAsync(id);
        }

        // 7. Kiểm tra dữ liệu đầu vào
        private static void ValidateAuthor(Author author)
        {
            if (author == null)
                throw new Exception("Thông tin Author không được null.");

            if (string.IsNullOrWhiteSpace(author.AuthorName))
                throw new Exception("Tên tác giả không được để trống.");

            if (author.BirthDate.HasValue &&
                author.DeathDate.HasValue &&
                author.DeathDate.Value < author.BirthDate.Value)
            {
                throw new Exception(
                    "Ngày mất không được trước ngày sinh.");
            }
        }
    }
}