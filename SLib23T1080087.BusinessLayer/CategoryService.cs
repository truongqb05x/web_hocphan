using SLib23T1080087.DataLayer.Interfaces;
using SLib23T1080087.Models.Entities;

namespace SLib23T1080087.BusinessLayer
{
    public class CategoryService
    {
        private readonly ICategoryResponsitory _repository;

        public CategoryService(ICategoryResponsitory repository)
        {
            _repository = repository ?? throw new Exception("ICategoryResponsitory không được null.");
        }

        public async Task<IEnumerable<Category>> ListAsync()
        {
            return await _repository.ListAsync();
        }

        public async Task<Category> GetAsync(int id)
        {
            if (id <= 0)
                throw new Exception("CategoryId phải lớn hơn 0.");

            var entity = await _repository.GetAsync(id);
            if (entity == null)
                throw new Exception("Không tìm thấy Thể loại có ID = " + id + ".");

            return entity;
        }

        public async Task<bool> AddAsync(Category entity)
        {
            ValidateEntity(entity);
            if (!await _repository.AddAsync(entity))
                throw new Exception("Thêm thể loại thất bại.");

            return true;
        }

        public async Task<bool> UpdateAsync(Category entity)
        {
            ValidateEntity(entity);
            if (entity.CategoryId <= 0)
                throw new Exception("CategoryId phải lớn hơn 0.");

            await GetAsync(entity.CategoryId);

            if (!await _repository.UpdateAsync(entity))
                throw new Exception("Cập nhật thể loại thất bại.");

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            if (id <= 0)
                throw new Exception("CategoryId phải lớn hơn 0.");

            await GetAsync(id);

            if (await _repository.InUseAsync(id))
                throw new Exception("Không thể xóa thể loại vì dữ liệu này đang được sử dụng.");

            if (!await _repository.DeleteAsync(id))
                throw new Exception("Xóa thể loại thất bại.");

            return true;
        }

        public async Task<bool> InUseAsync(int id)
        {
            if (id <= 0)
                throw new Exception("CategoryId phải lớn hơn 0.");

            await GetAsync(id);
            return await _repository.InUseAsync(id);
        }

        private static void ValidateEntity(Category entity)
        {
            if (entity == null)
                throw new Exception("Thông tin thể loại không được null.");

            if (string.IsNullOrWhiteSpace(entity.CategoryName))
            throw new Exception("Tên thể loại không được để trống.");
        if (entity.ParentCategoryId.HasValue && entity.ParentCategoryId.Value <= 0)
            throw new Exception("Mã thể loại cha phải lớn hơn 0.");
        if (entity.ParentCategoryId.HasValue && entity.ParentCategoryId.Value == entity.CategoryId && entity.CategoryId > 0)
            throw new Exception("Thể loại không thể là cha của chính nó.");
        }
    }
}
