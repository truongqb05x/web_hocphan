using SLib23T1080087.DataLayer.Interfaces;
using SLib23T1080087.Models.Entities;

namespace SLib23T1080087.BusinessLayer
{
    public class PublisherService
    {
        private readonly IPublisherResponsitory _repository;

        public PublisherService(IPublisherResponsitory repository)
        {
            _repository = repository ?? throw new Exception("IPublisherResponsitory không được null.");
        }

        public async Task<IEnumerable<Publisher>> ListAsync()
        {
            return await _repository.ListAsync();
        }

        public async Task<Publisher> GetAsync(int id)
        {
            if (id <= 0)
                throw new Exception("PublisherId phải lớn hơn 0.");

            var entity = await _repository.GetAsync(id);
            if (entity == null)
                throw new Exception("Không tìm thấy Nhà xuất bản có ID = " + id + ".");

            return entity;
        }

        public async Task<bool> AddAsync(Publisher entity)
        {
            ValidateEntity(entity);
            if (!await _repository.AddAsync(entity))
                throw new Exception("Thêm nhà xuất bản thất bại.");

            return true;
        }

        public async Task<bool> UpdateAsync(Publisher entity)
        {
            ValidateEntity(entity);
            if (entity.PublisherId <= 0)
                throw new Exception("PublisherId phải lớn hơn 0.");

            await GetAsync(entity.PublisherId);

            if (!await _repository.UpdateAsync(entity))
                throw new Exception("Cập nhật nhà xuất bản thất bại.");

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            if (id <= 0)
                throw new Exception("PublisherId phải lớn hơn 0.");

            await GetAsync(id);

            if (await _repository.InUseAsync(id))
                throw new Exception("Không thể xóa nhà xuất bản vì dữ liệu này đang được sử dụng.");

            if (!await _repository.DeleteAsync(id))
                throw new Exception("Xóa nhà xuất bản thất bại.");

            return true;
        }

        public async Task<bool> InUseAsync(int id)
        {
            if (id <= 0)
                throw new Exception("PublisherId phải lớn hơn 0.");

            await GetAsync(id);
            return await _repository.InUseAsync(id);
        }

        private static void ValidateEntity(Publisher entity)
        {
            if (entity == null)
                throw new Exception("Thông tin nhà xuất bản không được null.");

            if (string.IsNullOrWhiteSpace(entity.PublisherName))
            throw new Exception("Tên nhà xuất bản không được để trống.");
        }
    }
}
