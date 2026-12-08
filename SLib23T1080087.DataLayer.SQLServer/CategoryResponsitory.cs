using Dapper;
using SLib23T1080087.DataLayer.Interfaces;
using SLib23T1080087.Models.Entities;

namespace SLib23T1080087.DataLayer.SQLServer
{
    public class CategoryResponsitory : ICategoryResponsitory
    {
        private readonly DbHelper _dbHelper;

        public CategoryResponsitory(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public async Task<IEnumerable<Category>> ListAsync()
        {
            using var conn = _dbHelper.GetConnection();

            const string sql = @"
                SELECT *
                FROM dbo.Categories
                ORDER BY CategoryId";

            return await conn.QueryAsync<Category>(sql);
        }

        public async Task<bool> AddAsync(Category entity)
        {
            using var conn = _dbHelper.GetConnection();

            const string sql = @"
                INSERT INTO dbo.Categories
                    (CategoryName, ParentCategoryId, Description, IsActive)
                VALUES
                    (@CategoryName, @ParentCategoryId, @Description, @IsActive);
                SELECT CAST(SCOPE_IDENTITY() AS int);";

            entity.CategoryId = await conn.ExecuteScalarAsync<int>(sql, entity);
            return entity.CategoryId > 0;
        }

        public async Task<Category?> GetAsync(int id)
        {
            using var conn = _dbHelper.GetConnection();

            const string sql = @"
                SELECT *
                FROM dbo.Categories
                WHERE CategoryId = @Id";

            return await conn.QueryFirstOrDefaultAsync<Category>(
                sql, new { Id = id });
        }

        public async Task<bool> UpdateAsync(Category entity)
        {
            using var conn = _dbHelper.GetConnection();

            const string sql = @"
                UPDATE dbo.Categories
                SET CategoryName = @CategoryName,
                    ParentCategoryId = @ParentCategoryId,
                    Description = @Description,
                    IsActive = @IsActive
                WHERE CategoryId = @CategoryId";

            return await conn.ExecuteAsync(sql, entity) > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var conn = _dbHelper.GetConnection();

            if (await InUseAsync(id))
                return false;

            const string sql = @"
                DELETE FROM dbo.Categories
                WHERE CategoryId = @Id";

            return await conn.ExecuteAsync(sql, new { Id = id }) > 0;
        }

        public async Task<bool> InUseAsync(int id)
        {
            using var conn = _dbHelper.GetConnection();

            const string sql = @"
                SELECT CAST(
                    CASE WHEN
                        EXISTS (
                            SELECT 1
                            FROM dbo.BookCategories
                            WHERE CategoryId = @Id
                        )
                        OR EXISTS (
                            SELECT 1
                            FROM dbo.Categories
                            WHERE ParentCategoryId = @Id
                        )
                    THEN 1 ELSE 0 END
                AS bit)";

            return await conn.ExecuteScalarAsync<bool>(
                sql, new { Id = id });
        }
    }
}