using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace SLib23T1080087.Models.Constants
{
    /// <summary>
    /// Lớp khai báo các hằng số dùng chung liên quan đến cơ sở dữ liệu LibraryManagementDB.
    /// Các hằng số đại diện cho những giá trị cố định được sử dụng trong các cột
    /// có tập giá trị được quy định trước trong cơ sở dữ liệu.
    /// Tên hằng được đặt theo quy tắc TENBANG_TENCOT_GIATRI.
    /// </summary>
    public static class Constant
    {
        #region BookCopies - CopyCondition

        /// <summary>
        /// Đại diện cho tình trạng bản sao sách mới.
        /// Giá trị được lưu trong cột CopyCondition của bảng BookCopies.
        /// </summary>
        public const string BOOKCOPIES_COPYCONDITION_NEW = "New";

        /// <summary>
        /// Đại diện cho tình trạng bản sao sách tốt.
        /// Giá trị được lưu trong cột CopyCondition của bảng BookCopies.
        /// </summary>
        public const string BOOKCOPIES_COPYCONDITION_GOOD = "Good";

        /// <summary>
        /// Đại diện cho tình trạng bản sao sách ở mức trung bình.
        /// Giá trị được lưu trong cột CopyCondition của bảng BookCopies.
        /// </summary>
        public const string BOOKCOPIES_COPYCONDITION_FAIR = "Fair";

        /// <summary>
        /// Đại diện cho tình trạng bản sao sách bị hư hỏng.
        /// Giá trị được lưu trong cột CopyCondition của bảng BookCopies.
        /// </summary>
        public const string BOOKCOPIES_COPYCONDITION_DAMAGED = "Damaged";

        #endregion

        #region BookCopies - CopyStatus

        /// <summary>
        /// Đại diện cho bản sao sách đang sẵn sàng để cho mượn.
        /// Giá trị được lưu trong cột CopyStatus của bảng BookCopies.
        /// </summary>
        public const string BOOKCOPIES_COPYSTATUS_AVAILABLE = "Available";

        /// <summary>
        /// Đại diện cho bản sao sách đang được mượn.
        /// Giá trị được lưu trong cột CopyStatus của bảng BookCopies.
        /// </summary>
        public const string BOOKCOPIES_COPYSTATUS_ONLOAN = "OnLoan";

        /// <summary>
        /// Đại diện cho bản sao sách đang được đặt trước.
        /// Giá trị được lưu trong cột CopyStatus của bảng BookCopies.
        /// </summary>
        public const string BOOKCOPIES_COPYSTATUS_RESERVED = "Reserved";

        /// <summary>
        /// Đại diện cho bản sao sách bị mất.
        /// Giá trị được lưu trong cột CopyStatus của bảng BookCopies.
        /// </summary>
        public const string BOOKCOPIES_COPYSTATUS_LOST = "Lost";

        /// <summary>
        /// Đại diện cho bản sao sách đã bị loại khỏi danh mục lưu thông.
        /// Giá trị được lưu trong cột CopyStatus của bảng BookCopies.
        /// </summary>
        public const string BOOKCOPIES_COPYSTATUS_WITHDRAWN = "Withdrawn";

        #endregion

        #region Loans - LoanStatus

        /// <summary>
        /// Đại diện cho phiếu mượn đang có hiệu lực.
        /// Giá trị được lưu trong cột LoanStatus của bảng Loans.
        /// </summary>
        public const string LOANS_LOANSTATUS_ACTIVE = "Active";

        /// <summary>
        /// Đại diện cho phiếu mượn đã hoàn tất.
        /// Giá trị được lưu trong cột LoanStatus của bảng Loans.
        /// </summary>
        public const string LOANS_LOANSTATUS_COMPLETED = "Completed";

        /// <summary>
        /// Đại diện cho phiếu mượn đã bị hủy.
        /// Giá trị được lưu trong cột LoanStatus của bảng Loans.
        /// </summary>
        public const string LOANS_LOANSTATUS_CANCELLED = "Cancelled";

        #endregion

        #region LoanItems - ItemStatus

        /// <summary>
        /// Đại diện cho chi tiết mượn sách đang trong trạng thái mượn.
        /// Giá trị được lưu trong cột ItemStatus của bảng LoanItems.
        /// </summary>
        public const string LOANITEMS_ITEMSTATUS_BORROWED = "Borrowed";

        /// <summary>
        /// Đại diện cho chi tiết mượn sách đã được trả.
        /// Giá trị được lưu trong cột ItemStatus của bảng LoanItems.
        /// </summary>
        public const string LOANITEMS_ITEMSTATUS_RETURNED = "Returned";

        /// <summary>
        /// Đại diện cho chi tiết mượn sách bị mất.
        /// Giá trị được lưu trong cột ItemStatus của bảng LoanItems.
        /// </summary>
        public const string LOANITEMS_ITEMSTATUS_LOST = "Lost";

        #endregion

        #region LoanItems - ReturnCondition

        /// <summary>
        /// Đại diện cho tình trạng sách mới khi được trả.
        /// Giá trị được lưu trong cột ReturnCondition của bảng LoanItems.
        /// </summary>
        public const string LOANITEMS_RETURNCONDITION_NEW = "New";

        /// <summary>
        /// Đại diện cho tình trạng sách tốt khi được trả.
        /// Giá trị được lưu trong cột ReturnCondition của bảng LoanItems.
        /// </summary>
        public const string LOANITEMS_RETURNCONDITION_GOOD = "Good";

        /// <summary>
        /// Đại diện cho tình trạng sách ở mức trung bình khi được trả.
        /// Giá trị được lưu trong cột ReturnCondition của bảng LoanItems.
        /// </summary>
        public const string LOANITEMS_RETURNCONDITION_FAIR = "Fair";

        /// <summary>
        /// Đại diện cho tình trạng sách bị hư hỏng khi được trả.
        /// Giá trị được lưu trong cột ReturnCondition của bảng LoanItems.
        /// </summary>
        public const string LOANITEMS_RETURNCONDITION_DAMAGED = "Damaged";

        #endregion

        #region Members - Gender

        /// <summary>
        /// Đại diện cho giới tính nam của độc giả.
        /// Giá trị được lưu trong cột Gender của bảng Members.
        /// </summary>
        public const string MEMBERS_GENDER_MALE = "Male";

        /// <summary>
        /// Đại diện cho giới tính nữ của độc giả.
        /// Giá trị được lưu trong cột Gender của bảng Members.
        /// </summary>
        public const string MEMBERS_GENDER_FEMALE = "Female";

        /// <summary>
        /// Đại diện cho giới tính khác của độc giả.
        /// Giá trị được lưu trong cột Gender của bảng Members.
        /// </summary>
        public const string MEMBERS_GENDER_OTHER = "Other";

        #endregion

        #region Members - MemberStatus

        /// <summary>
        /// Đại diện cho độc giả đang hoạt động.
        /// Giá trị được lưu trong cột MemberStatus của bảng Members.
        /// </summary>
        public const string MEMBERS_MEMBERSTATUS_ACTIVE = "Active";

        /// <summary>
        /// Đại diện cho độc giả đang bị tạm ngưng quyền sử dụng thư viện.
        /// Giá trị được lưu trong cột MemberStatus của bảng Members.
        /// </summary>
        public const string MEMBERS_MEMBERSTATUS_SUSPENDED = "Suspended";

        /// <summary>
        /// Đại diện cho độc giả đã hết hạn đăng ký.
        /// Giá trị được lưu trong cột MemberStatus của bảng Members.
        /// </summary>
        public const string MEMBERS_MEMBERSTATUS_EXPIRED = "Expired";

        /// <summary>
        /// Đại diện cho độc giả đã đóng tài khoản thành viên.
        /// Giá trị được lưu trong cột MemberStatus của bảng Members.
        /// </summary>
        public const string MEMBERS_MEMBERSTATUS_CLOSED = "Closed";

        #endregion

        #region Role
        /// <summary>
        /// EmployeeRole - Role
        /// </summary>
        public const string EMPLOYEEROLE_ROLE_ADMIN = "Admin";
        public const string EMPLOYEEROLE_ROLE_EMPLOYEE = "Employee";
        #endregion
    }
}
