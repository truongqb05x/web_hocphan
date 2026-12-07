using SLib23T1080087.DataLayer.Interfaces;
using SLib23T1080087.Models.DTOs;
using SLib23T1080087.Models.Entities;
using SLib23T1080087.Models.InputModels;

namespace SLib23T1080087.BusinessLayer
{
    public class MemberService(
        IMemberResponsitory memberResponsitory,
        IMemberTypeResponsitory memberTypeResponsitory)
    {
        public async Task<PagedResult<MemberDTO>> SearchAsync(
            MemberFilterInput filter)
        {
            filter ??= new MemberFilterInput();

            filter.Page = Math.Max(1, filter.Page);
            filter.PageSize = Math.Clamp(filter.PageSize, 1, 100);

            return await memberResponsitory.SearchAsync(filter);
        }

        public async Task<MemberDTO> GetAsync(int memberId)
        {
            if (memberId <= 0)
                throw new Exception("Mã độc giả không hợp lệ.");

            var member = await memberResponsitory.GetAsync(memberId);

            return member
                ?? throw new Exception("Không tìm thấy độc giả.");
        }

        public async Task<int> AddAsync(Member member)
        {
            ValidateMember(member);

            var memberTypes = await memberTypeResponsitory.ListAsync();

            var memberType = memberTypes.FirstOrDefault(
                x => x.MemberTypeId == member.MemberTypeId);

            if (memberType == null || !memberType.IsActive)
                throw new Exception("Loại độc giả không tồn tại hoặc đã ngừng hoạt động.");

            member.MemberCode = member.MemberCode.Trim();
            member.FullName = member.FullName.Trim();
            member.RegisteredAt = DateTime.Now;
            member.MemberStatus = "Active";

            if (member.ExpiredAt.HasValue &&
                member.ExpiredAt.Value.Date < DateTime.Today)
            {
                throw new Exception("Ngày hết hạn thẻ không được nhỏ hơn ngày hiện tại.");
            }

            return await memberResponsitory.AddAsync(member);
        }

        public async Task<bool> UpdateInfoAsync(Member member)
        {
            if (member.MemberId <= 0)
                throw new Exception("Mã độc giả không hợp lệ.");

            ValidateMember(member);

            var existing = await memberResponsitory.GetAsync(member.MemberId);

            if (existing == null)
                throw new Exception("Không tìm thấy độc giả.");

            var memberTypes = await memberTypeResponsitory.ListAsync();

            var memberType = memberTypes.FirstOrDefault(
                x => x.MemberTypeId == member.MemberTypeId);

            if (memberType == null || !memberType.IsActive)
                throw new Exception("Loại độc giả không tồn tại hoặc đã ngừng hoạt động.");

            member.MemberCode = member.MemberCode.Trim();
            member.FullName = member.FullName.Trim();

            // Các trường trạng thái, ngày đăng ký và ngày hết hạn
            // không được lấy từ form cập nhật.
            return await memberResponsitory.UpdateInfoAsync(member);
        }

        public async Task<bool> ToggleStatusAsync(int memberId)
        {
            if (memberId <= 0)
                throw new Exception("Mã độc giả không hợp lệ.");

            var member = await memberResponsitory.GetAsync(memberId);

            if (member == null)
                throw new Exception("Không tìm thấy độc giả.");

            string newStatus;

            if (member.MemberStatus == "Active")
            {
                newStatus = "Suspended";
            }
            else if (member.MemberStatus == "Suspended")
            {
                newStatus = "Active";
            }
            else
            {
                throw new Exception(
                    "Chỉ độc giả đang hoạt động hoặc đang tạm khóa mới được phép thay đổi trạng thái.");
            }

            return await memberResponsitory.UpdateStatusAsync(
                memberId, newStatus);
        }

        public async Task<bool> RenewCardAsync(
            int memberId,
            DateTime newExpiredAt)
        {
            if (memberId <= 0)
                throw new Exception("Mã độc giả không hợp lệ.");

            var member = await memberResponsitory.GetAsync(memberId);

            if (member == null)
                throw new Exception("Không tìm thấy độc giả.");

            if (newExpiredAt.Date <= DateTime.Today)
                throw new Exception("Ngày hết hạn mới phải lớn hơn ngày hiện tại.");

            if (member.ExpiredAt.HasValue &&
                newExpiredAt.Date <= member.ExpiredAt.Value.Date)
            {
                throw new Exception(
                    "Ngày hết hạn mới phải lớn hơn ngày hết hạn hiện tại.");
            }

            return await memberResponsitory.RenewCardAsync(
                memberId, newExpiredAt);
        }

        public async Task<bool> DeleteAsync(int memberId)
        {
            if (memberId <= 0)
                throw new Exception("Mã độc giả không hợp lệ.");

            var member = await memberResponsitory.GetAsync(memberId);

            if (member == null)
                throw new Exception("Không tìm thấy độc giả.");

            if (await memberResponsitory.InUseAsync(memberId))
            {
                throw new Exception(
                    "Không thể xóa độc giả vì độc giả đã phát sinh phiếu mượn.");
            }

            return await memberResponsitory.DeleteAsync(memberId);
        }

        private static void ValidateMember(Member member)
        {
            if (member == null)
                throw new Exception("Thông tin độc giả không được để trống.");

            if (string.IsNullOrWhiteSpace(member.MemberCode))
                throw new Exception("Mã thẻ độc giả không được để trống.");

            if (member.MemberCode.Trim().Length > 30)
                throw new Exception("Mã thẻ không được vượt quá 30 ký tự.");

            if (string.IsNullOrWhiteSpace(member.FullName))
                throw new Exception("Họ tên độc giả không được để trống.");

            if (member.FullName.Trim().Length > 200)
                throw new Exception("Họ tên không được vượt quá 200 ký tự.");

            if (member.MemberTypeId <= 0)
                throw new Exception("Vui lòng chọn loại độc giả.");

            if (member.DateOfBirth.HasValue &&
                member.DateOfBirth.Value.Date > DateTime.Today)
            {
                throw new Exception("Ngày sinh không được lớn hơn ngày hiện tại.");
            }

            if (!string.IsNullOrWhiteSpace(member.Email) &&
                !System.Text.RegularExpressions.Regex.IsMatch(
                    member.Email.Trim(),
                    @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                throw new Exception("Email không hợp lệ.");
            }

            if (!string.IsNullOrWhiteSpace(member.Phone) &&
                !System.Text.RegularExpressions.Regex.IsMatch(
                    member.Phone.Trim(),
                    @"^\+?[0-9]{9,15}$"))
            {
                throw new Exception("Số điện thoại không hợp lệ.");
            }

            if (member.Gender != null &&
                !new[] { "Male", "Female", "Other" }
                    .Contains(member.Gender))
            {
                throw new Exception("Giới tính không hợp lệ.");
            }
        }
    }
}