
using Dapper;
using SLib23T1080087.DataLayer.Interfaces;
using SLib23T1080087.Models.DTOs;
using SLib23T1080087.Models.Entities;
using SLib23T1080087.Models.InputModels;

namespace SLib23T1080087.DataLayer.SQLServer
{
    /// <summary>
    /// Thực hiện các thao tác dữ liệu quản lý đầu sách bằng Dapper.
    /// </summary>
    public class BookResponsitory : IBookResponsitory
    {
        private readonly DbHelper _dbHelper;

        public BookResponsitory(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public async Task<PagedResult<BookDTO>> SearchAsync(
            BookFilterInput filter)
        {
            using var connection = _dbHelper.GetConnection();

            var conditions = new List<string>();
            var parameters = new DynamicParameters();

            if (!string.IsNullOrWhiteSpace(filter.Keyword))
            {
                conditions.Add("""
                (
                    b.Title LIKE @Keyword
                    OR b.Subtitle LIKE @Keyword
                )
                """);

                        parameters.Add(
                            "Keyword",
                    $"%{filter.Keyword.Trim()}%");
            }

            if (filter.CategoryId.HasValue)
            {
                conditions.Add("""
                    EXISTS (
                        SELECT 1
                        FROM dbo.BookCategories bc
                        WHERE bc.BookId = b.BookId
                          AND bc.CategoryId = @CategoryId
                    )
                    """);

                parameters.Add("CategoryId", filter.CategoryId);
            }

            if (filter.AuthorId.HasValue)
            {
                conditions.Add("""
                    EXISTS (
                        SELECT 1
                        FROM dbo.BookAuthors ba
                        WHERE ba.BookId = b.BookId
                          AND ba.AuthorId = @AuthorId
                    )
                    """);

                parameters.Add("AuthorId", filter.AuthorId);
            }

            if (filter.IsActive.HasValue)
            {
                conditions.Add("b.IsActive = @IsActive");
                parameters.Add("IsActive", filter.IsActive);
            }

            switch (filter.AvailabilityFilter)
            {
                case "available":
                    conditions.Add("""
                        EXISTS (
                            SELECT 1
                            FROM dbo.BookCopies bc
                            WHERE bc.BookId = b.BookId
                              AND bc.CopyStatus = 'Available'
                        )
                        """);
                    break;

                case "out_of_stock":
                    conditions.Add("""
                        EXISTS (
                            SELECT 1
                            FROM dbo.BookCopies bc
                            WHERE bc.BookId = b.BookId
                        )
                        AND NOT EXISTS (
                            SELECT 1
                            FROM dbo.BookCopies bc
                            WHERE bc.BookId = b.BookId
                              AND bc.CopyStatus = 'Available'
                        )
                        """);
                    break;

                case "no_copies":
                    conditions.Add("""
                        NOT EXISTS (
                            SELECT 1
                            FROM dbo.BookCopies bc
                            WHERE bc.BookId = b.BookId
                        )
                        """);
                    break;
            }

            var orderByClause = filter.SortBy switch
            {
                "title" => "ORDER BY b.Title ASC, b.BookId DESC",
                "year_desc" => "ORDER BY ISNULL(b.PublicationYear, 0) DESC, b.BookId DESC",
                _ => "ORDER BY b.BookId DESC"
            };

            var whereClause = conditions.Count > 0
                ? "WHERE " + string.Join(" AND ", conditions)
                : string.Empty;

            var countSql = $"""
                SELECT COUNT(*)
                FROM dbo.Books b
                {whereClause};
                """;

            var totalItems = await connection.ExecuteScalarAsync<int>(
                countSql, parameters);

            var page = Math.Max(1, filter.Page);
            var pageSize = Math.Clamp(filter.PageSize, 1, 100);

            parameters.Add("Offset", (page - 1) * pageSize);
            parameters.Add("PageSize", pageSize);

            var sql = $"""
                SELECT
                    b.*,
                    p.PublisherName,
                    l.LanguageName,
                    ISNULL(copyStats.TotalCopies, 0) AS TotalCopies,
                    ISNULL(copyStats.AvailableCopies, 0) AS AvailableCopies
                FROM dbo.Books b
                LEFT JOIN dbo.Publishers p
                    ON b.PublisherId = p.PublisherId
                LEFT JOIN dbo.Languages l
                    ON b.LanguageId = l.LanguageId
                OUTER APPLY (
                    SELECT
                        COUNT(*) AS TotalCopies,
                        ISNULL(SUM(CASE WHEN bc.CopyStatus = 'Available' THEN 1 ELSE 0 END), 0) AS AvailableCopies
                    FROM dbo.BookCopies bc
                    WHERE bc.BookId = b.BookId
                ) copyStats
                {whereClause}
                {orderByClause}
                OFFSET @Offset ROWS
                FETCH NEXT @PageSize ROWS ONLY;
                """;

            var books = (await connection.QueryAsync<BookDTO>(
                sql, parameters)).ToList();

            if (books.Count > 0)
            {
                var bookIds = books.Select(x => x.BookId).ToArray();

                const string categorySql = """
                    SELECT
                        bc.BookId,
                        c.CategoryId,
                        c.CategoryName
                    FROM dbo.BookCategories bc
                    INNER JOIN dbo.Categories c
                        ON bc.CategoryId = c.CategoryId
                    WHERE bc.BookId IN @BookIds
                    ORDER BY c.CategoryName;
                    """;

                var categories = await connection.QueryAsync<dynamic>(
                    categorySql, new { BookIds = bookIds });

                var categoryLookup = categories
                    .GroupBy(x => (int)x.BookId)
                    .ToDictionary(g => g.Key, g => g.ToList());

                const string authorSql = """
                    SELECT
                        ba.BookId,
                        a.AuthorId,
                        a.AuthorName
                    FROM dbo.BookAuthors ba
                    INNER JOIN dbo.Authors a
                        ON ba.AuthorId = a.AuthorId
                    WHERE ba.BookId IN @BookIds
                    ORDER BY ba.BookId, ba.AuthorOrder;
                    """;

                var authors = await connection.QueryAsync<dynamic>(
                    authorSql, new { BookIds = bookIds });

                var authorLookup = authors
                    .GroupBy(x => (int)x.BookId)
                    .ToDictionary(g => g.Key, g => g.ToList());

                foreach (var book in books)
                {
                    if (categoryLookup.TryGetValue(
                        book.BookId, out var categoryItems))
                    {
                        book.CategoryIds = categoryItems
                            .Select(x => (int)x.CategoryId)
                            .ToList();

                        book.CategoryNames = categoryItems
                            .Select(x => (string)x.CategoryName)
                            .ToList();
                    }

                    if (authorLookup.TryGetValue(
                        book.BookId, out var authorItems))
                    {
                        book.AuthorIds = authorItems
                            .Select(x => (int)x.AuthorId)
                            .ToList();

                        book.AuthorNames = authorItems
                            .Select(x => (string)x.AuthorName)
                            .ToList();
                    }
                }
            }

            return new PagedResult<BookDTO>
            {
                Items = books,
                TotalItems = totalItems,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<BookDTO?> GetAsync(int bookId)
        {
            using var connection = _dbHelper.GetConnection();

            const string sql = """
                SELECT
                    b.*,
                    p.PublisherName,
                    l.LanguageName
                FROM dbo.Books b
                LEFT JOIN dbo.Publishers p
                    ON b.PublisherId = p.PublisherId
                LEFT JOIN dbo.Languages l
                    ON b.LanguageId = l.LanguageId
                WHERE b.BookId = @BookId;

                SELECT
                    bc.CategoryId,
                    c.CategoryName
                FROM dbo.BookCategories bc
                INNER JOIN dbo.Categories c
                    ON bc.CategoryId = c.CategoryId
                WHERE bc.BookId = @BookId
                ORDER BY c.CategoryName;

                SELECT
                    ba.AuthorId,
                    a.AuthorName
                FROM dbo.BookAuthors ba
                INNER JOIN dbo.Authors a
                    ON ba.AuthorId = a.AuthorId
                WHERE ba.BookId = @BookId
                ORDER BY ba.AuthorOrder;
                """;

            using var multi = await connection.QueryMultipleAsync(
                sql, new { BookId = bookId });

            var book = await multi.ReadSingleOrDefaultAsync<BookDTO>();

            if (book == null)
                return null;

            var categories = (await multi.ReadAsync<dynamic>()).ToList();

            book.CategoryIds = categories
                .Select(x => (int)x.CategoryId).ToList();

            book.CategoryNames = categories
                .Select(x => (string)x.CategoryName).ToList();

            var authors = (await multi.ReadAsync<dynamic>()).ToList();

            book.AuthorIds = authors
                .Select(x => (int)x.AuthorId).ToList();

            book.AuthorNames = authors
                .Select(x => (string)x.AuthorName).ToList();

            return book;
        }

        public async Task<BookDTO?> GetByIsbnAsync(string isbn, int? excludeBookId = null)
        {
            const string sql = """
                SELECT TOP 1
                    b.*,
                    p.PublisherName,
                    l.LanguageName
                FROM dbo.Books b
                LEFT JOIN dbo.Publishers p
                    ON b.PublisherId = p.PublisherId
                LEFT JOIN dbo.Languages l
                    ON b.LanguageId = l.LanguageId
                WHERE b.ISBN = @ISBN
                  AND (@ExcludeBookId IS NULL OR b.BookId <> @ExcludeBookId);
                """;

            using var connection = _dbHelper.GetConnection();
            return await connection.QueryFirstOrDefaultAsync<BookDTO>(
                sql,
                new { ISBN = isbn, ExcludeBookId = excludeBookId });
        }

        public async Task<int> AddAsync(BookInput input)
        {
            using var connection = _dbHelper.GetConnection();
            connection.Open();

            using var transaction = connection.BeginTransaction();

            try
            {
                const string sql = """
                    INSERT INTO dbo.Books
                    (
                        ISBN, Title, Subtitle,
                        PublisherId, LanguageId,
                        PublicationYear, Edition,
                        Description, PageCount,
                        CoverImagePath, IsActive
                    )
                    VALUES
                    (
                        @ISBN, @Title, @Subtitle,
                        @PublisherId, @LanguageId,
                        @PublicationYear, @Edition,
                        @Description, @PageCount,
                        @CoverImagePath, @IsActive
                    );

                    SELECT CAST(SCOPE_IDENTITY() AS INT);
                    """;

                var bookId = await connection.ExecuteScalarAsync<int>(
                    sql, input, transaction);

                await SaveCategoriesAsync(
                    connection, transaction,
                    bookId, input.CategoryIds);

                await SaveAuthorsAsync(
                    connection, transaction,
                    bookId, input.AuthorIds);

                transaction.Commit();

                return bookId;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public async Task<bool> UpdateAsync(BookInput input)
        {
            using var connection = _dbHelper.GetConnection();
            connection.Open();

            using var transaction = connection.BeginTransaction();

            try
            {
                const string sql = """
                    UPDATE dbo.Books
                    SET
                        ISBN = @ISBN,
                        Title = @Title,
                        Subtitle = @Subtitle,
                        PublisherId = @PublisherId,
                        LanguageId = @LanguageId,
                        PublicationYear = @PublicationYear,
                        Edition = @Edition,
                        Description = @Description,
                        PageCount = @PageCount,
                        CoverImagePath = @CoverImagePath,
                        IsActive = @IsActive,
                        UpdatedAt = SYSDATETIME()
                    WHERE BookId = @BookId;
                    """;

                var affected = await connection.ExecuteAsync(
                    sql, input, transaction);

                if (affected == 0)
                {
                    transaction.Rollback();
                    return false;
                }

                await connection.ExecuteAsync(
                    "DELETE FROM dbo.BookCategories WHERE BookId = @BookId;",
                    new { input.BookId }, transaction);

                await connection.ExecuteAsync(
                    "DELETE FROM dbo.BookAuthors WHERE BookId = @BookId;",
                    new { input.BookId }, transaction);

                await SaveCategoriesAsync(
                    connection, transaction,
                    input.BookId, input.CategoryIds);

                await SaveAuthorsAsync(
                    connection, transaction,
                    input.BookId, input.AuthorIds);

                transaction.Commit();

                return true;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public Task UpdateAuthorsAsync(int bookId, IEnumerable<int> authorIds)
        {
            return ReplaceBookRelationsAsync(
                "DELETE FROM dbo.BookAuthors WHERE BookId = @BookId;",
                bookId,
                (conn, tx) => SaveAuthorsAsync(conn, tx, bookId, authorIds));
        }

        public Task UpdateCategoriesAsync(int bookId, IEnumerable<int> categoryIds)
        {
            return ReplaceBookRelationsAsync(
                "DELETE FROM dbo.BookCategories WHERE BookId = @BookId;",
                bookId,
                (conn, tx) => SaveCategoriesAsync(conn, tx, bookId, categoryIds));
        }

        private async Task ReplaceBookRelationsAsync(
            string deleteSql,
            int bookId,
            Func<System.Data.IDbConnection, System.Data.IDbTransaction, Task> insertAction)
        {
            using var connection = _dbHelper.GetConnection();
            connection.Open();

            using var transaction = connection.BeginTransaction();
            try
            {
                await connection.ExecuteAsync(deleteSql, new { BookId = bookId }, transaction);
                await insertAction(connection, transaction);
                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        private static async Task SaveCategoriesAsync(
            System.Data.IDbConnection connection,
            System.Data.IDbTransaction transaction,
            int bookId,
            IEnumerable<int> categoryIds)
        {
            const string sql = """
                INSERT INTO dbo.BookCategories (BookId, CategoryId)
                VALUES (@BookId, @CategoryId);
                """;

            var ids = categoryIds.Distinct().ToList();

            foreach (var categoryId in ids)
            {
                await connection.ExecuteAsync(
                    sql,
                    new { BookId = bookId, CategoryId = categoryId },
                    transaction);
            }
        }

        private static async Task SaveAuthorsAsync(
            System.Data.IDbConnection connection,
            System.Data.IDbTransaction transaction,
            int bookId,
            IEnumerable<int> authorIds)
        {
            const string sql = """
                INSERT INTO dbo.BookAuthors
                (
                    BookId, AuthorId, AuthorOrder, Contribution
                )
                VALUES
                (
                    @BookId, @AuthorId, @AuthorOrder, NULL
                );
                """;

            var ids = authorIds.Distinct().ToList();

            for (var i = 0; i < ids.Count; i++)
            {
                await connection.ExecuteAsync(
                    sql,
                    new
                    {
                        BookId = bookId,
                        AuthorId = ids[i],
                        AuthorOrder = i + 1
                    },
                    transaction);
            }
        }

        public async Task<BookDeleteInfo?> GetDeleteInfoAsync(int bookId)
        {
            using var connection = _dbHelper.GetConnection();

            const string sql = """
                SELECT
                    b.BookId,
                    b.Title,
                    (
                        SELECT COUNT(*)
                        FROM dbo.BookAuthors ba
                        WHERE ba.BookId = b.BookId
                    ) AS AuthorCount,
                    (
                        SELECT COUNT(*)
                        FROM dbo.BookCategories bc
                        WHERE bc.BookId = b.BookId
                    ) AS CategoryCount,
                    (
                        SELECT COUNT(*)
                        FROM dbo.BookCopies cp
                        WHERE cp.BookId = b.BookId
                    ) AS CopyCount
                FROM dbo.Books b
                WHERE b.BookId = @BookId;
                """;

            return await connection.QuerySingleOrDefaultAsync<BookDeleteInfo>(
                sql, new { BookId = bookId });
        }

        public async Task<bool> DeleteAsync(int bookId)
        {
            using var connection = _dbHelper.GetConnection();
            connection.Open();

            using var transaction = connection.BeginTransaction();

            try
            {
                const string sql = """
                    DELETE FROM dbo.BookAuthors
                    WHERE BookId = @BookId;

                    DELETE FROM dbo.BookCategories
                    WHERE BookId = @BookId;

                    DELETE FROM dbo.Books
                    WHERE BookId = @BookId;
                    """;

                var affected = await connection.ExecuteAsync(
                    sql, new { BookId = bookId }, transaction);

                transaction.Commit();

                return affected > 0;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
    }
}
