using Dapper;
using SLib23T1080087.DataLayer.Interfaces;
using SLib23T1080087.Models.Entities;

namespace SLib23T1080087.DataLayer.SQLServer
{
    public class MemberTypeResponsitory : IMemberTypeResponsitory
    {
        private readonly DbHelper _dbHelper;

        public MemberTypeResponsitory(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public async Task<IEnumerable<MemberType>> ListAsync()
        {
            using var conn = _dbHelper.GetConnection();

            const string sql = @"
                SELECT *
                FROM dbo.MemberTypes
                ORDER BY MemberTypeId";

            return await conn.QueryAsync<MemberType>(sql);
        }

        public async Task<bool> AddAsync(MemberType entity)
        {
            using var conn = _dbHelper.GetConnection();

            const string sql = @"
                INSERT INTO dbo.MemberTypes
                    (TypeName, MaxActiveLoans, LoanPeriodDays,
                     MaxRenewals, IsActive)
                VALUES
                    (@TypeName, @MaxActiveLoans, @LoanPeriodDays,
                     @MaxRenewals, @IsActive)";

            return await conn.ExecuteAsync(sql, entity) > 0;
        }

        public async Task<MemberType?> GetAsync(int id)
        {
            using var conn = _dbHelper.GetConnection();

            const string sql = @"
                SELECT *
                FROM dbo.MemberTypes
                WHERE MemberTypeId = @Id";

            return await conn.QueryFirstOrDefaultAsync<MemberType>(
                sql, new { Id = id });
        }

        public async Task<bool> UpdateAsync(MemberType entity)
        {
            using var conn = _dbHelper.GetConnection();

            const string sql = @"
                UPDATE dbo.MemberTypes
                SET TypeName = @TypeName,
                    MaxActiveLoans = @MaxActiveLoans,
                    LoanPeriodDays = @LoanPeriodDays,
                    MaxRenewals = @MaxRenewals,
                    IsActive = @IsActive
                WHERE MemberTypeId = @MemberTypeId";

            return await conn.ExecuteAsync(sql, entity) > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var conn = _dbHelper.GetConnection();

            if (await InUseAsync(id))
                return false;

            const string sql = @"
                DELETE FROM dbo.MemberTypes
                WHERE MemberTypeId = @Id";

            return await conn.ExecuteAsync(sql, new { Id = id }) > 0;
        }

        public async Task<bool> InUseAsync(int id)
        {
            using var conn = _dbHelper.GetConnection();

            const string sql = @"
                SELECT CAST(
                    CASE WHEN EXISTS (
                        SELECT 1
                        FROM dbo.Members
                        WHERE MemberTypeId = @Id
                    )
                    THEN 1 ELSE 0 END
                AS bit)";

            return await conn.ExecuteScalarAsync<bool>(
                sql, new { Id = id });
        }
    }
}