
using Dapper;
using SLib23T1080087.DataLayer.Interfaces;
using SLib23T1080087.Models.DTOs;
using SLib23T1080087.Models.InputModels;

namespace SLib23T1080087.DataLayer.SQLServer
{
    public class BookCopyResponsitory : IBookCopyResponsitory
    {
        private readonly DbHelper _dbHelper;

        public BookCopyResponsitory(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        /// <summary>
        /// Tìm kiếm và phân trang danh sách bản sao sách.
        /// </summary>
        public async Task<PagedResult<BookCopyDTO>> SearchAsync(
            BookCopyFilterInput filter)
        {
            using var connection = _dbHelper.GetConnection();
            await connection.OpenAsync();

            var conditions = new List<string>();
            var parameters = new DynamicParameters();

            if (!string.IsNullOrWhiteSpace(filter.Keyword))
            {
                conditions.Add("""
                    (
                        bc.Barcode LIKE @Keyword
                        OR b.Title LIKE @Keyword
                    )
                    """);

                parameters.Add(
                    "Keyword",
                    $"%{filter.Keyword.Trim()}%");
            }

            if (filter.BookId.HasValue)
            {
                conditions.Add("bc.BookId = @BookId");
                parameters.Add("BookId", filter.BookId.Value);
            }

            if (filter.LocationId.HasValue)
            {
                conditions.Add("bc.LocationId = @LocationId");
                parameters.Add("LocationId", filter.LocationId.Value);
            }

            if (!string.IsNullOrWhiteSpace(filter.CopyStatus))
            {
                conditions.Add("bc.CopyStatus = @CopyStatus");
                parameters.Add("CopyStatus", filter.CopyStatus);
            }

            if (!string.IsNullOrWhiteSpace(filter.CopyCondition))
            {
                conditions.Add("bc.CopyCondition = @CopyCondition");
                parameters.Add("CopyCondition", filter.CopyCondition);
            }

            var whereClause = conditions.Count > 0
                ? "WHERE " + string.Join(" AND ", conditions)
                : string.Empty;

            var countSql = $"""
                SELECT COUNT(*)
                FROM dbo.BookCopies bc
                INNER JOIN dbo.Books b ON bc.BookId = b.BookId
                {whereClause};
                """;

            var totalItems = await connection.ExecuteScalarAsync<int>(
                countSql, parameters);

            filter.Page = Math.Max(1, filter.Page);
            filter.PageSize = Math.Clamp(filter.PageSize, 1, 100);

            parameters.Add("Offset", (filter.Page - 1) * filter.PageSize);
            parameters.Add("PageSize", filter.PageSize);

            var sql = $"""
                SELECT
                    bc.BookCopyId,
                    bc.BookId,
                    bc.Barcode,
                    bc.LocationId,
                    bc.AcquisitionDate,
                    bc.AcquisitionPrice,
                    bc.CopyCondition,
                    bc.CopyStatus,
                    bc.Notes,
                    b.Title AS BookTitle,
                    b.ISBN,
                    l.LocationName
                FROM dbo.BookCopies bc
                INNER JOIN dbo.Books b
                    ON bc.BookId = b.BookId
                LEFT JOIN dbo.Locations l
                    ON bc.LocationId = l.LocationId
                {whereClause}
                ORDER BY bc.BookCopyId DESC
                OFFSET @Offset ROWS
                FETCH NEXT @PageSize ROWS ONLY;
                """;

            var items = await connection.QueryAsync<BookCopyDTO>(
                sql, parameters);

            return new PagedResult<BookCopyDTO>
            {
                Items = items,
                TotalItems = totalItems,
                Page = filter.Page,
                PageSize = filter.PageSize
            };
        }

        /// <summary>
        /// Lấy thông tin chi tiết một bản sao sách.
        /// </summary>
        public async Task<BookCopyDTO?> GetAsync(int bookCopyId)
        {
            const string sql = """
                SELECT
                    bc.BookCopyId,
                    bc.BookId,
                    bc.Barcode,
                    bc.LocationId,
                    bc.AcquisitionDate,
                    bc.AcquisitionPrice,
                    bc.CopyCondition,
                    bc.CopyStatus,
                    bc.Notes,
                    b.Title AS BookTitle,
                    b.ISBN,
                    l.LocationName
                FROM dbo.BookCopies bc
                INNER JOIN dbo.Books b
                    ON bc.BookId = b.BookId
                LEFT JOIN dbo.Locations l
                    ON bc.LocationId = l.LocationId
                WHERE bc.BookCopyId = @BookCopyId;
                """;

            using var connection = _dbHelper.GetConnection();

            return await connection.QueryFirstOrDefaultAsync<BookCopyDTO>(
                sql, new { BookCopyId = bookCopyId });
        }

        /// <summary>
        /// Kiểm tra mã vạch đã được sử dụng hay chưa.
        /// </summary>
        public async Task<bool> BarcodeExistsAsync(
            string barcode,
            int? excludeBookCopyId = null)
        {
            const string sql = """
                SELECT COUNT(1)
                FROM dbo.BookCopies
                WHERE Barcode = @Barcode
                  AND (@ExcludeBookCopyId IS NULL
                       OR BookCopyId <> @ExcludeBookCopyId);
                """;

            using var connection = _dbHelper.GetConnection();

            var count = await connection.ExecuteScalarAsync<int>(
                sql,
                new
                {
                    Barcode = barcode,
                    ExcludeBookCopyId = excludeBookCopyId
                });

            return count > 0;
        }

        /// <summary>
        /// Thêm một bản sao sách mới.
        /// </summary>
        public async Task<int> AddAsync(BookCopyInput input)
        {
            const string sql = """
                INSERT INTO dbo.BookCopies
                (
                    BookId,
                    Barcode,
                    LocationId,
                    AcquisitionDate,
                    AcquisitionPrice,
                    CopyCondition,
                    CopyStatus,
                    Notes
                )
                OUTPUT INSERTED.BookCopyId
                VALUES
                (
                    @BookId,
                    @Barcode,
                    @LocationId,
                    @AcquisitionDate,
                    @AcquisitionPrice,
                    @CopyCondition,
                    @CopyStatus,
                    @Notes
                );
                """;

            using var connection = _dbHelper.GetConnection();

            return await connection.ExecuteScalarAsync<int>(sql, input);
        }

        public async Task<int> GetNextBarcodeNumberAsync(string prefix)
        {
            const string sql = """
                SELECT ISNULL(
                    MAX(TRY_CAST(SUBSTRING(Barcode, LEN(@Prefix) + 1, 50) AS INT)),
                    0
                ) + 1
                FROM dbo.BookCopies
                WHERE LEFT(Barcode, LEN(@Prefix)) = @Prefix
                  AND LEN(Barcode) > LEN(@Prefix)
                  AND TRY_CAST(SUBSTRING(Barcode, LEN(@Prefix) + 1, 50) AS INT) IS NOT NULL;
                """;

            using var connection = _dbHelper.GetConnection();
            return await connection.ExecuteScalarAsync<int>(sql, new { Prefix = prefix });
        }

        public async Task<List<string>> GetExistingBarcodesAsync(IEnumerable<string> barcodes)
        {
            var list = barcodes.Distinct().ToList();
            if (list.Count == 0)
                return new List<string>();

            const string sql = """
                SELECT Barcode
                FROM dbo.BookCopies
                WHERE Barcode IN @Barcodes;
                """;

            using var connection = _dbHelper.GetConnection();
            var existing = await connection.QueryAsync<string>(sql, new { Barcodes = list });
            return existing.ToList();
        }

        public async Task<int> AddBulkAsync(IEnumerable<BookCopyInput> copies)
        {
            var copyList = copies.ToList();
            if (copyList.Count == 0)
                return 0;

            const string sql = """
                INSERT INTO dbo.BookCopies
                (
                    BookId,
                    Barcode,
                    LocationId,
                    AcquisitionDate,
                    AcquisitionPrice,
                    CopyCondition,
                    CopyStatus,
                    Notes
                )
                VALUES
                (
                    @BookId,
                    @Barcode,
                    @LocationId,
                    @AcquisitionDate,
                    @AcquisitionPrice,
                    @CopyCondition,
                    @CopyStatus,
                    @Notes
                );
                """;

            using var connection = _dbHelper.GetConnection();
            await connection.OpenAsync();

            using var transaction = connection.BeginTransaction();
            try
            {
                var affected = await connection.ExecuteAsync(sql, copyList, transaction);
                transaction.Commit();
                return affected;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        /// <summary>
        /// Cập nhật thông tin bản sao sách.
        /// </summary>
        public async Task<bool> UpdateAsync(BookCopyInput input)
        {
            const string sql = """
                UPDATE dbo.BookCopies
                SET
                    BookId = @BookId,
                    Barcode = @Barcode,
                    LocationId = @LocationId,
                    AcquisitionDate = @AcquisitionDate,
                    AcquisitionPrice = @AcquisitionPrice,
                    CopyCondition = @CopyCondition,
                    CopyStatus = @CopyStatus,
                    Notes = @Notes
                WHERE BookCopyId = @BookCopyId;
                """;

            using var connection = _dbHelper.GetConnection();

            var affected = await connection.ExecuteAsync(sql, input);

            return affected > 0;
        }

        /// <summary>
        /// Lấy thông tin kiểm tra điều kiện xóa bản sao.
        /// </summary>
        public async Task<BookCopyDeleteInfo?> GetDeleteInfoAsync(
            int bookCopyId)
        {
            const string sql = """
                SELECT
                    bc.BookCopyId,
                    bc.Barcode,
                    b.Title AS BookTitle,

                    (
                        SELECT COUNT(*)
                        FROM dbo.LoanItems li
                        WHERE li.BookCopyId = bc.BookCopyId
                    ) AS LoanItemCount,

                    (
                        SELECT COUNT(*)
                        FROM dbo.LoanItems li
                        WHERE li.BookCopyId = bc.BookCopyId
                          AND li.ItemStatus = 'Borrowed'
                          AND li.ReturnedAt IS NULL
                    ) AS ActiveLoanCount

                FROM dbo.BookCopies bc
                INNER JOIN dbo.Books b
                    ON bc.BookId = b.BookId
                WHERE bc.BookCopyId = @BookCopyId;
                """;

            using var connection = _dbHelper.GetConnection();

            return await connection.QueryFirstOrDefaultAsync<BookCopyDeleteInfo>(
                sql, new { BookCopyId = bookCopyId });
        }

        /// <summary>
        /// Xóa bản sao nếu chưa có lịch sử mượn.
        /// </summary>
        public async Task<bool> DeleteAsync(int bookCopyId)
        {
            const string sql = """
                DELETE FROM dbo.BookCopies
                WHERE BookCopyId = @BookCopyId
                  AND NOT EXISTS
                  (
                      SELECT 1
                      FROM dbo.LoanItems
                      WHERE LoanItems.BookCopyId = BookCopies.BookCopyId
                  );
                """;

            using var connection = _dbHelper.GetConnection();

            var affected = await connection.ExecuteAsync(
                sql, new { BookCopyId = bookCopyId });

            return affected > 0;
        }

        public async Task<int> BatchUpdateLocationAsync(IEnumerable<int> bookCopyIds, int? locationId)
        {
            var ids = bookCopyIds.Distinct().ToArray();
            if (ids.Length == 0)
                return 0;

            const string sql = """
                UPDATE dbo.BookCopies
                SET
                    LocationId = @LocationId,
                    UpdatedAt = SYSDATETIME()
                WHERE BookCopyId IN @Ids;
                """;

            using var connection = _dbHelper.GetConnection();
            return await connection.ExecuteAsync(sql, new { Ids = ids, LocationId = locationId });
        }

        public async Task<int> BatchWithdrawAsync(IEnumerable<int> bookCopyIds, string reasonNote)
        {
            var ids = bookCopyIds.Distinct().ToArray();
            if (ids.Length == 0)
                return 0;

            const string sql = """
                UPDATE dbo.BookCopies
                SET
                    CopyStatus = 'Withdrawn',
                    Notes = CASE
                        WHEN Notes IS NULL OR LTRIM(RTRIM(Notes)) = '' THEN @ReasonNote
                        ELSE Notes + ' | Thanh lý: ' + @ReasonNote
                    END,
                    UpdatedAt = SYSDATETIME()
                WHERE BookCopyId IN @Ids
                  AND CopyStatus <> 'OnLoan';
                """;

            using var connection = _dbHelper.GetConnection();
            return await connection.ExecuteAsync(sql, new { Ids = ids, ReasonNote = reasonNote });
        }
    }
}
