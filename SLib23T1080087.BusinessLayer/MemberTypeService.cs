using SLib23T1080087.DataLayer.Interfaces;
using SLib23T1080087.Models.Entities;

namespace SLib23T1080087.BusinessLayer
{
    public class MemberTypeService
    {
        private readonly IMemberTypeResponsitory _repository;

        public MemberTypeService(IMemberTypeResponsitory repository)
        {
            _repository = repository ?? throw new Exception("IMemberTypeResponsitory không được null.");
        }

        public async Task<IEnumerable<MemberType>> ListAsync()
        {
            return await _repository.ListAsync();
        }

        public async Task<MemberType> GetAsync(int id)
        {
            if (id <= 0)
                throw new Exception("MemberTypeId phải lớn hơn 0.");

            var entity = await _repository.GetAsync(id);
            if (entity == null)
                throw new Exception("Không tìm thấy Loại độc giả có ID = " + id + ".");

            return entity;
        }

        public async Task<bool> AddAsync(MemberType entity)
        {
            ValidateEntity(entity);
            if (!await _repository.AddAsync(entity))
                throw new Exception("Thêm loại độc giả thất bại.");

            return true;
        }

        public async Task<bool> UpdateAsync(MemberType entity)
        {
            ValidateEntity(entity);
            if (entity.MemberTypeId <= 0)
                throw new Exception("MemberTypeId phải lớn hơn 0.");

            await GetAsync(entity.MemberTypeId);

            if (!await _repository.UpdateAsync(entity))
                throw new Exception("Cập nhật loại độc giả thất bại.");

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            if (id <= 0)
                throw new Exception("MemberTypeId phải lớn hơn 0.");

            await GetAsync(id);

            if (await _repository.InUseAsync(id))
                throw new Exception("Không thể xóa loại độc giả vì dữ liệu này đang được sử dụng.");

            if (!await _repository.DeleteAsync(id))
                throw new Exception("Xóa loại độc giả thất bại.");

            return true;
        }

        public async Task<bool> InUseAsync(int id)
        {
            if (id <= 0)
                throw new Exception("MemberTypeId phải lớn hơn 0.");

            await GetAsync(id);
            return await _repository.InUseAsync(id);
        }

        private static void ValidateEntity(MemberType entity)
        {
            if (entity == null)
                throw new Exception("Thông tin loại độc giả không được null.");

            if (string.IsNullOrWhiteSpace(entity.TypeName))
            throw new Exception("Tên loại độc giả không được để trống.");
        if (entity.MaxActiveLoans < 0)
            throw new Exception("Số lượt mượn tối đa không được âm.");
        if (entity.LoanPeriodDays <= 0)
            throw new Exception("Số ngày mượn phải lớn hơn 0.");
        if (entity.MaxRenewals < 0)
            throw new Exception("Số lần gia hạn tối đa không được âm.");
        }
    }
}
