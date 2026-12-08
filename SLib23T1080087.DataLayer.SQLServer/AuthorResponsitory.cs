using Dapper;
using SLib23T1080087.DataLayer.Interfaces;
using SLib23T1080087.Models.Entities;

namespace SLib23T1080087.DataLayer.SQLServer
{
    public class AuthorResponsitory : IAuthorResponsitory
    {
        private readonly DbHelper _dbHelper;

        public AuthorResponsitory(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public async Task<IEnumerable<Author>> ListAsync()
        {
            using var conn = _dbHelper.GetConnection();

            const string sql = @"
                SELECT *
                FROM dbo.Authors
                ORDER BY AuthorId";

            return await conn.QueryAsync<Author>(sql);
        }

        public async Task<bool> AddAsync(Author entity)
        {
            using var conn = _dbHelper.GetConnection();

            const string sql = @"
                INSERT INTO dbo.Authors
                    (AuthorName, Biography, BirthDate, DeathDate, IsActive)
                VALUES
                    (@AuthorName, @Biography, @BirthDate, @DeathDate, @IsActive);
                SELECT CAST(SCOPE_IDENTITY() AS int);";

            entity.AuthorId = await conn.ExecuteScalarAsync<int>(sql, entity);
            return entity.AuthorId > 0;
        }

        public async Task<Author?> GetAsync(int id)
        {
            using var conn = _dbHelper.GetConnection();

            const string sql = @"
                SELECT *
                FROM dbo.Authors
                WHERE AuthorId = @Id";

            return await conn.QueryFirstOrDefaultAsync<Author>(
                sql, new { Id = id });
        }

        public async Task<bool> UpdateAsync(Author entity)
        {
            using var conn = _dbHelper.GetConnection();

            const string sql = @"
                UPDATE dbo.Authors
                SET AuthorName = @AuthorName,
                    Biography = @Biography,
                    BirthDate = @BirthDate,
                    DeathDate = @DeathDate,
                    IsActive = @IsActive
                WHERE AuthorId = @AuthorId";

            return await conn.ExecuteAsync(sql, entity) > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var conn = _dbHelper.GetConnection();

            if (await InUseAsync(id))
                return false;

            const string sql = @"
                DELETE FROM dbo.Authors
                WHERE AuthorId = @Id";

            return await conn.ExecuteAsync(sql, new { Id = id }) > 0;
        }

        public async Task<bool> InUseAsync(int id)
        {
            using var conn = _dbHelper.GetConnection();

            const string sql = @"
                SELECT CAST(
                    CASE WHEN EXISTS (
                        SELECT 1
                        FROM dbo.BookAuthors
                        WHERE AuthorId = @Id
                    )
                    THEN 1 ELSE 0 END
                AS bit)";

            return await conn.ExecuteScalarAsync<bool>(
                sql, new { Id = id });
        }
    }
}