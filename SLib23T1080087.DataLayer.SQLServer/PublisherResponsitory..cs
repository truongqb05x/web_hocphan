using Dapper;
using SLib23T1080087.DataLayer.Interfaces;
using SLib23T1080087.Models.Entities;

namespace SLib23T1080087.DataLayer.SQLServer
{
    public class PublisherResponsitory : IPublisherResponsitory
    {
        private readonly DbHelper _dbHelper;

        public PublisherResponsitory(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public async Task<IEnumerable<Publisher>> ListAsync()
        {
            using var conn = _dbHelper.GetConnection();

            const string sql = @"
                SELECT *
                FROM dbo.Publishers
                ORDER BY PublisherId";

            return await conn.QueryAsync<Publisher>(sql);
        }

        public async Task<bool> AddAsync(Publisher entity)
        {
            using var conn = _dbHelper.GetConnection();

            const string sql = @"
                INSERT INTO dbo.Publishers
                    (PublisherName, Address, Phone, Email, Website, IsActive)
                VALUES
                    (@PublisherName, @Address, @Phone, @Email, @Website, @IsActive)";

            return await conn.ExecuteAsync(sql, entity) > 0;
        }

        public async Task<Publisher?> GetAsync(int id)
        {
            using var conn = _dbHelper.GetConnection();

            const string sql = @"
                SELECT *
                FROM dbo.Publishers
                WHERE PublisherId = @Id";

            return await conn.QueryFirstOrDefaultAsync<Publisher>(
                sql, new { Id = id });
        }

        public async Task<bool> UpdateAsync(Publisher entity)
        {
            using var conn = _dbHelper.GetConnection();

            const string sql = @"
                UPDATE dbo.Publishers
                SET PublisherName = @PublisherName,
                    Address = @Address,
                    Phone = @Phone,
                    Email = @Email,
                    Website = @Website,
                    IsActive = @IsActive
                WHERE PublisherId = @PublisherId";

            return await conn.ExecuteAsync(sql, entity) > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var conn = _dbHelper.GetConnection();

            if (await InUseAsync(id))
                return false;

            const string sql = @"
                DELETE FROM dbo.Publishers
                WHERE PublisherId = @Id";

            return await conn.ExecuteAsync(sql, new { Id = id }) > 0;
        }

        public async Task<bool> InUseAsync(int id)
        {
            using var conn = _dbHelper.GetConnection();

            const string sql = @"
                SELECT CAST(
                    CASE WHEN EXISTS (
                        SELECT 1
                        FROM dbo.Books
                        WHERE PublisherId = @Id
                    )
                    THEN 1 ELSE 0 END
                AS bit)";

            return await conn.ExecuteScalarAsync<bool>(
                sql, new { Id = id });
        }
    }
}