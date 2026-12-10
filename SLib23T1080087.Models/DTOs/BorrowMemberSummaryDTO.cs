namespace SLib23T1080087.Models.DTOs
{
    /// <summary>
    /// Thông tin hạn mức và trạng thái đủ điều kiện mượn sách của độc giả.
    /// </summary>
    public class BorrowMemberSummaryDTO
    {
        public int MemberId { get; set; }
        public string MemberCode { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string MemberTypeName { get; set; } = string.Empty;
        public string MemberStatus { get; set; } = string.Empty;
        public DateTime? ExpiredAt { get; set; }

        public int MaxActiveLoans { get; set; }
        public int LoanPeriodDays { get; set; }
        public int MaxRenewals { get; set; }
        public bool MemberTypeIsActive { get; set; }

        public int ActiveBorrowedCount { get; set; }
        public int OverdueCount { get; set; }

        public int RemainingQuota => Math.Max(0, MaxActiveLoans - ActiveBorrowedCount);

        public bool IsExpired => ExpiredAt.HasValue && ExpiredAt.Value.Date < DateTime.Today;

        public bool CanBorrow =>
            string.Equals(MemberStatus, "Active", StringComparison.OrdinalIgnoreCase) &&
            MemberTypeIsActive &&
            !IsExpired &&
            OverdueCount == 0 &&
            RemainingQuota > 0;

        public string? BlockReason
        {
            get
            {
                if (!string.Equals(MemberStatus, "Active", StringComparison.OrdinalIgnoreCase))
                    return $"Thẻ độc giả đang ở trạng thái \"{MemberStatus}\", không thể mượn sách.";
                if (!MemberTypeIsActive)
                    return "Loại độc giả của thẻ này đang ngừng áp dụng.";
                if (IsExpired)
                    return $"Thẻ độc giả đã hết hạn từ ngày {ExpiredAt:dd/MM/yyyy}.";
                if (OverdueCount > 0)
                    return $"Độc giả đang có {OverdueCount} cuốn quá hạn chưa trả.";
                if (RemainingQuota <= 0)
                    return $"Độc giả đã đạt giới hạn tối đa {MaxActiveLoans} cuốn đang mượn.";
                return null;
            }
        }
    }
}
