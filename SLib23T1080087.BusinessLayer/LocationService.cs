using SLib23T1080087.DataLayer.Interfaces;
using SLib23T1080087.Models.Entities;

namespace SLib23T1080087.BusinessLayer
{
    public class LocationService
    {
        private readonly ILocationResponsitory _repository;

        public LocationService(ILocationResponsitory repository)
        {
            _repository = repository ?? throw new Exception("ILocationResponsitory không được null.");
        }

        public async Task<IEnumerable<Location>> ListAsync()
        {
            return await _repository.ListAsync();
        }

        public async Task<Location> GetAsync(int id)
        {
            if (id <= 0)
                throw new Exception("LocationId phải lớn hơn 0.");

            var entity = await _repository.GetAsync(id);
            if (entity == null)
                throw new Exception("Không tìm thấy Vị trí lưu trữ có ID = " + id + ".");

            return entity;
        }

        public async Task<bool> AddAsync(Location entity)
        {
            ValidateEntity(entity);
            if (!await _repository.AddAsync(entity))
                throw new Exception("Thêm vị trí lưu trữ thất bại.");

            return true;
        }

        public async Task<bool> UpdateAsync(Location entity)
        {
            ValidateEntity(entity);
            if (entity.LocationId <= 0)
                throw new Exception("LocationId phải lớn hơn 0.");

            await GetAsync(entity.LocationId);

            if (!await _repository.UpdateAsync(entity))
                throw new Exception("Cập nhật vị trí lưu trữ thất bại.");

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            if (id <= 0)
                throw new Exception("LocationId phải lớn hơn 0.");

            await GetAsync(id);

            if (await _repository.InUseAsync(id))
                throw new Exception("Không thể xóa vị trí lưu trữ vì dữ liệu này đang được sử dụng.");

            if (!await _repository.DeleteAsync(id))
                throw new Exception("Xóa vị trí lưu trữ thất bại.");

            return true;
        }

        public async Task<bool> InUseAsync(int id)
        {
            if (id <= 0)
                throw new Exception("LocationId phải lớn hơn 0.");

            await GetAsync(id);
            return await _repository.InUseAsync(id);
        }

        private static void ValidateEntity(Location entity)
        {
            if (entity == null)
                throw new Exception("Thông tin vị trí lưu trữ không được null.");

            if (string.IsNullOrWhiteSpace(entity.LocationCode))
            throw new Exception("Mã vị trí không được để trống.");
        if (string.IsNullOrWhiteSpace(entity.LocationName))
            throw new Exception("Tên vị trí không được để trống.");
        }
    }
}
