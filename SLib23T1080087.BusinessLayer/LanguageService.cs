using SLib23T1080087.DataLayer.Interfaces;
using SLib23T1080087.Models.Entities;

namespace SLib23T1080087.BusinessLayer
{
    public class LanguageService
    {
        private readonly ILanguageResponsitory _repository;

        public LanguageService(ILanguageResponsitory repository)
        {
            _repository = repository ?? throw new Exception("ILanguageResponsitory không được null.");
        }

        public async Task<IEnumerable<Language>> ListAsync()
        {
            return await _repository.ListAsync();
        }

        public async Task<Language> GetAsync(int id)
        {
            if (id <= 0)
                throw new Exception("LanguageId phải lớn hơn 0.");

            var entity = await _repository.GetAsync(id);
            if (entity == null)
                throw new Exception("Không tìm thấy Ngôn ngữ có ID = " + id + ".");

            return entity;
        }

        public async Task<bool> AddAsync(Language entity)
        {
            ValidateEntity(entity);
            if (!await _repository.AddAsync(entity))
                throw new Exception("Thêm ngôn ngữ thất bại.");

            return true;
        }

        public async Task<bool> UpdateAsync(Language entity)
        {
            ValidateEntity(entity);
            if (entity.LanguageId <= 0)
                throw new Exception("LanguageId phải lớn hơn 0.");

            await GetAsync(entity.LanguageId);

            if (!await _repository.UpdateAsync(entity))
                throw new Exception("Cập nhật ngôn ngữ thất bại.");

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            if (id <= 0)
                throw new Exception("LanguageId phải lớn hơn 0.");

            await GetAsync(id);

            if (await _repository.InUseAsync(id))
                throw new Exception("Không thể xóa ngôn ngữ vì dữ liệu này đang được sử dụng.");

            if (!await _repository.DeleteAsync(id))
                throw new Exception("Xóa ngôn ngữ thất bại.");

            return true;
        }

        public async Task<bool> InUseAsync(int id)
        {
            if (id <= 0)
                throw new Exception("LanguageId phải lớn hơn 0.");

            await GetAsync(id);
            return await _repository.InUseAsync(id);
        }

        private static void ValidateEntity(Language entity)
        {
            if (entity == null)
                throw new Exception("Thông tin ngôn ngữ không được null.");

            if (string.IsNullOrWhiteSpace(entity.LanguageCode))
            throw new Exception("Mã ngôn ngữ không được để trống.");
        if (string.IsNullOrWhiteSpace(entity.LanguageName))
            throw new Exception("Tên ngôn ngữ không được để trống.");
        }
    }
}
