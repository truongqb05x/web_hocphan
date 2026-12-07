using Dapper;
using SLib23T1080087.DataLayer.Interfaces;
using SLib23T1080087.Models.Entities;

namespace SLib23T1080087.DataLayer.SQLServer
{
    public class LocationResponsitory : ILocationResponsitory
    {
        private readonly DbHelper _dbHelper;

        public LocationResponsitory(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public async Task<IEnumerable<Location>> ListAsync()
        {
            using var conn = _dbHelper.GetConnection();

            const string sql = @"
                SELECT *
                FROM dbo.Locations
                ORDER BY LocationId";

            return await conn.QueryAsync<Location>(sql);
        }

        public async Task<bool> AddAsync(Location entity)
        {
            using var conn = _dbHelper.GetConnection();

            const string sql = @"
                INSERT INTO dbo.Locations
                    (LocationCode, LocationName, Floor, Room, Shelf,
                     Description, IsActive)
                VALUES
                    (@LocationCode, @LocationName, @Floor, @Room, @Shelf,
                     @Description, @IsActive)";

            return await conn.ExecuteAsync(sql, entity) > 0;
        }

        public async Task<Location?> GetAsync(int id)
        {
            using var conn = _dbHelper.GetConnection();

            const string sql = @"
                SELECT *
                FROM dbo.Locations
                WHERE LocationId = @Id";

            return await conn.QueryFirstOrDefaultAsync<Location>(
                sql, new { Id = id });
        }

        public async Task<bool> UpdateAsync(Location entity)
        {
            using var conn = _dbHelper.GetConnection();

            const string sql = @"
                UPDATE dbo.Locations
                SET LocationCode = @LocationCode,
                    LocationName = @LocationName,
                    Floor = @Floor,
                    Room = @Room,
                    Shelf = @Shelf,
                    Description = @Description,
                    IsActive = @IsActive
                WHERE LocationId = @LocationId";

            return await conn.ExecuteAsync(sql, entity) > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var conn = _dbHelper.GetConnection();

            if (await InUseAsync(id))
                return false;

            const string sql = @"
                DELETE FROM dbo.Locations
                WHERE LocationId = @Id";

            return await conn.ExecuteAsync(sql, new { Id = id }) > 0;
        }

        public async Task<bool> InUseAsync(int id)
        {
            using var conn = _dbHelper.GetConnection();

            const string sql = @"
                SELECT CAST(
                    CASE WHEN EXISTS (
                        SELECT 1
                        FROM dbo.BookCopies
                        WHERE LocationId = @Id
                    )
                    THEN 1 ELSE 0 END
                AS bit)";

            return await conn.ExecuteScalarAsync<bool>(
                sql, new { Id = id });
        }
    }
}