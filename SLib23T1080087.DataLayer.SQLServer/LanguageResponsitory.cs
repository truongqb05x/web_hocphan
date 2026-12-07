using Dapper;
using SLib23T1080087.DataLayer.Interfaces;
using SLib23T1080087.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLib23T1080087.DataLayer.SQLServer
{
    public class LanguageResponsitory : ILanguageResponsitory
    {
        private readonly DbHelper _dbHelper;

        public LanguageResponsitory(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public async Task<IEnumerable<Language>> ListAsync()
        {
            using var conn = _dbHelper.GetConnection();

            const string sql = @"
                SELECT *
                FROM dbo.Languages
                ORDER BY LanguageId";

            return await conn.QueryAsync<Language>(sql);
        }

        public async Task<bool> AddAsync(Language entity)
        {
            using var conn = _dbHelper.GetConnection();

            const string sql = @"
                INSERT INTO dbo.Languages
                    (LanguageCode, LanguageName, IsActive)
                VALUES
                    (@LanguageCode, @LanguageName, @IsActive)";

            return await conn.ExecuteAsync(sql, entity) > 0;
        }

        public async Task<Language?> GetAsync(int id)
        {
            using var conn = _dbHelper.GetConnection();

            const string sql = @"
                SELECT *
                FROM dbo.Languages
                WHERE LanguageId = @Id";

            return await conn.QueryFirstOrDefaultAsync<Language>(
                sql, new { Id = id });
        }

        public async Task<bool> UpdateAsync(Language entity)
        {
            using var conn = _dbHelper.GetConnection();

            const string sql = @"
                UPDATE dbo.Languages
                SET LanguageCode = @LanguageCode,
                    LanguageName = @LanguageName,
                    IsActive = @IsActive
                WHERE LanguageId = @LanguageId";

            return await conn.ExecuteAsync(sql, entity) > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var conn = _dbHelper.GetConnection();

            if (await InUseAsync(id))
                return false;

            const string sql = @"
                DELETE FROM dbo.Languages
                WHERE LanguageId = @Id";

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
                        WHERE LanguageId = @Id
                    )
                    THEN 1 ELSE 0 END
                AS bit)";

            return await conn.ExecuteScalarAsync<bool>(
                sql, new { Id = id });
        }
    }
}
