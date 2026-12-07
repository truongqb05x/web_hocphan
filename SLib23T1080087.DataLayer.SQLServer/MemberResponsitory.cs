using Dapper;
using SLib23T1080087.DataLayer.Interfaces;
using SLib23T1080087.Models.DTOs;
using SLib23T1080087.Models.Entities;
using SLib23T1080087.Models.InputModels;

namespace SLib23T1080087.DataLayer.SQLServer
{
    public class MemberResponsitory(DbHelper dbHelper)
        : IMemberResponsitory
    {
        // 1. Tìm kiếm, lọc và phân trang
        public async Task<PagedResult<MemberDTO>> SearchAsync(
            MemberFilterInput filter)
        {
            using var connection = dbHelper.GetConnection();

            filter.Page = Math.Max(1, filter.Page);
            filter.PageSize = Math.Clamp(filter.PageSize, 1, 100);

            var offset = (filter.Page - 1) * filter.PageSize;

            var sqlWhere = @"
                WHERE
                    (@Keyword IS NULL
                     OR m.FullName LIKE N'%' + @Keyword + N'%')

                    AND (@MemberTypeId IS NULL
                         OR m.MemberTypeId = @MemberTypeId)

                    AND (@MemberStatus IS NULL
                         OR m.MemberStatus = @MemberStatus)
            ";

            var parameters = new
            {
                Keyword = string.IsNullOrWhiteSpace(filter.Keyword)
                    ? null
                    : filter.Keyword.Trim(),

                filter.MemberTypeId,

                MemberStatus = string.IsNullOrWhiteSpace(filter.MemberStatus)
                    ? null
                    : filter.MemberStatus.Trim(),

                Offset = offset,
                filter.PageSize
            };

            var sql = $@"
                SELECT COUNT(*)
                FROM dbo.Members m
                {sqlWhere};

                SELECT
                    m.*,
                    mt.TypeName AS MemberTypeName
                FROM dbo.Members m
                INNER JOIN dbo.MemberTypes mt
                    ON m.MemberTypeId = mt.MemberTypeId
                {sqlWhere}
                ORDER BY m.MemberId DESC
                OFFSET @Offset ROWS
                FETCH NEXT @PageSize ROWS ONLY;
            ";

            using var multi = await connection.QueryMultipleAsync(
                sql, parameters);

            var totalItems = await multi.ReadSingleAsync<int>();
            var items = await multi.ReadAsync<MemberDTO>();

            return new PagedResult<MemberDTO>
            {
                Items = items,
                TotalItems = totalItems,
                Page = filter.Page,
                PageSize = filter.PageSize
            };
        }

        // 2. Lấy chi tiết độc giả
        public async Task<MemberDTO?> GetAsync(int memberId)
        {
            using var connection = dbHelper.GetConnection();

            const string sql = @"
                SELECT
                    m.*,
                    mt.TypeName AS MemberTypeName
                FROM dbo.Members m
                INNER JOIN dbo.MemberTypes mt
                    ON m.MemberTypeId = mt.MemberTypeId
                WHERE m.MemberId = @MemberId;
            ";

            return await connection.QueryFirstOrDefaultAsync<MemberDTO>(
                sql, new { MemberId = memberId });
        }

        // 3. Thêm độc giả
        public async Task<int> AddAsync(Member member)
        {
            using var connection = dbHelper.GetConnection();

            const string sql = @"
                INSERT INTO dbo.Members
                (
                    MemberCode,
                    MemberTypeId,
                    FullName,
                    DateOfBirth,
                    Gender,
                    Email,
                    Phone,
                    Address,
                    Organization,
                    RegisteredAt,
                    ExpiredAt,
                    MemberStatus,
                    Notes
                )
                OUTPUT INSERTED.MemberId
                VALUES
                (
                    @MemberCode,
                    @MemberTypeId,
                    @FullName,
                    @DateOfBirth,
                    @Gender,
                    @Email,
                    @Phone,
                    @Address,
                    @Organization,
                    @RegisteredAt,
                    @ExpiredAt,
                    @MemberStatus,
                    @Notes
                );
            ";

            return await connection.ExecuteScalarAsync<int>(sql, member);
        }

        // 4. Cập nhật thông tin cơ bản
        // Không cập nhật RegisteredAt, ExpiredAt, MemberStatus
        public async Task<bool> UpdateInfoAsync(Member member)
        {
            using var connection = dbHelper.GetConnection();

            const string sql = @"
                UPDATE dbo.Members
                SET
                    MemberCode = @MemberCode,
                    MemberTypeId = @MemberTypeId,
                    FullName = @FullName,
                    DateOfBirth = @DateOfBirth,
                    Gender = @Gender,
                    Email = @Email,
                    Phone = @Phone,
                    Address = @Address,
                    Organization = @Organization,
                    Notes = @Notes
                WHERE MemberId = @MemberId;
            ";

            var affectedRows = await connection.ExecuteAsync(sql, member);

            return affectedRows > 0;
        }

        // 5. Cập nhật trạng thái
        public async Task<bool> UpdateStatusAsync(
            int memberId,
            string memberStatus)
        {
            using var connection = dbHelper.GetConnection();

            const string sql = @"
                UPDATE dbo.Members
                SET MemberStatus = @MemberStatus
                WHERE MemberId = @MemberId;
            ";

            var affectedRows = await connection.ExecuteAsync(sql, new
            {
                MemberId = memberId,
                MemberStatus = memberStatus
            });

            return affectedRows > 0;
        }

        // 6. Gia hạn thẻ
        public async Task<bool> RenewCardAsync(
            int memberId,
            DateTime newExpiredAt)
        {
            using var connection = dbHelper.GetConnection();

            const string sql = @"
                UPDATE dbo.Members
                SET ExpiredAt = @NewExpiredAt
                WHERE MemberId = @MemberId;
            ";

            var affectedRows = await connection.ExecuteAsync(sql, new
            {
                MemberId = memberId,
                NewExpiredAt = newExpiredAt.Date
            });

            return affectedRows > 0;
        }

        // 7. Kiểm tra độc giả có phát sinh phiếu mượn hay không
        public async Task<bool> InUseAsync(int memberId)
        {
            using var connection = dbHelper.GetConnection();

            const string sql = @"
                SELECT CASE
                    WHEN EXISTS
                    (
                        SELECT 1
                        FROM dbo.Loans
                        WHERE MemberId = @MemberId
                    )
                    THEN 1 ELSE 0
                END;
            ";

            return await connection.ExecuteScalarAsync<bool>(
                sql, new { MemberId = memberId });
        }

        // 8. Xóa độc giả
        public async Task<bool> DeleteAsync(int memberId)
        {
            using var connection = dbHelper.GetConnection();

            const string sql = @"
                DELETE FROM dbo.Members
                WHERE MemberId = @MemberId;
            ";

            var affectedRows = await connection.ExecuteAsync(
                sql, new { MemberId = memberId });

            return affectedRows > 0;
        }
    }
}