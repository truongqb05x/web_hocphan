using Dapper;
using SLib23T1080087.DataLayer.Interfaces;
using SLib23T1080087.Models.DTOs;
using SLib23T1080087.Models.InputModels;

namespace SLib23T1080087.DataLayer.SQLServer
{
    /// <summary>
    /// Thực hiện các thao tác dữ liệu mượn và trả sách bằng Dapper.
    /// </summary>
    public class LoanResponsitory : ILoanResponsitory
    {
        private readonly DbHelper _dbHelper;

        public LoanResponsitory(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public async Task<PagedResult<LoanDTO>> SearchLoansAsync(LoanFilterInput filter)
        {
            using var connection = _dbHelper.GetConnection();

            var conditions = new List<string>();
            var parameters = new DynamicParameters();

            if (!string.IsNullOrWhiteSpace(filter.Keyword))
            {
                conditions.Add("""
                    (
                        l.LoanCode LIKE @Keyword
                        OR m.MemberCode LIKE @Keyword
                        OR m.FullName LIKE @Keyword
                        OR EXISTS (
                            SELECT 1
                            FROM dbo.LoanItems li
                            INNER JOIN dbo.BookCopies bc ON li.BookCopyId = bc.BookCopyId
                            INNER JOIN dbo.Books b ON bc.BookId = b.BookId
                            WHERE li.LoanId = l.LoanId
                              AND (bc.Barcode LIKE @Keyword OR b.Title LIKE @Keyword)
                        )
                    )
                    """);
                parameters.Add("Keyword", $"%{filter.Keyword.Trim()}%");
            }

            if (filter.MemberId.HasValue)
            {
                conditions.Add("l.MemberId = @MemberId");
                parameters.Add("MemberId", filter.MemberId.Value);
            }

            if (!string.IsNullOrWhiteSpace(filter.LoanStatus))
            {
                conditions.Add("l.LoanStatus = @LoanStatus");
                parameters.Add("LoanStatus", filter.LoanStatus.Trim());
            }

            if (filter.OnlyOverdue)
            {
                conditions.Add("""
                    EXISTS (
                        SELECT 1
                        FROM dbo.LoanItems li
                        WHERE li.LoanId = l.LoanId
                          AND li.ItemStatus = 'Borrowed'
                          AND li.DueAt < SYSDATETIME()
                    )
                    """);
            }

            var whereClause = conditions.Count > 0
                ? "WHERE " + string.Join(" AND ", conditions)
                : string.Empty;

            var countSql = $"""
                SELECT COUNT(*)
                FROM dbo.Loans l
                INNER JOIN dbo.Members m ON l.MemberId = m.MemberId
                {whereClause};
                """;

            var totalItems = await connection.ExecuteScalarAsync<int>(countSql, parameters);

            var page = Math.Max(1, filter.Page);
            var pageSize = Math.Clamp(filter.PageSize, 1, 100);
            parameters.Add("Offset", (page - 1) * pageSize);
            parameters.Add("PageSize", pageSize);

            var sql = $"""
                SELECT
                    l.*,
                    m.MemberCode,
                    m.FullName AS MemberFullName,
                    mt.TypeName AS MemberTypeName,
                    NULLIF(LTRIM(RTRIM(ISNULL(e.LastName, N'') + N' ' + ISNULL(e.FirstName, N''))), N'') AS EmployeeName,
                    ISNULL(stats.TotalItems, 0) AS TotalItems,
                    ISNULL(stats.BorrowedCount, 0) AS BorrowedCount,
                    ISNULL(stats.ReturnedCount, 0) AS ReturnedCount,
                    ISNULL(stats.LostCount, 0) AS LostCount,
                    ISNULL(stats.OverdueCount, 0) AS OverdueCount,
                    stats.NearestDueAt
                FROM dbo.Loans l
                INNER JOIN dbo.Members m ON l.MemberId = m.MemberId
                INNER JOIN dbo.MemberTypes mt ON m.MemberTypeId = mt.MemberTypeId
                LEFT JOIN dbo.Employees e ON l.EmployeeId = e.EmployeeId
                OUTER APPLY (
                    SELECT
                        COUNT(*) AS TotalItems,
                        ISNULL(SUM(CASE WHEN li.ItemStatus = 'Borrowed' THEN 1 ELSE 0 END), 0) AS BorrowedCount,
                        ISNULL(SUM(CASE WHEN li.ItemStatus = 'Returned' THEN 1 ELSE 0 END), 0) AS ReturnedCount,
                        ISNULL(SUM(CASE WHEN li.ItemStatus = 'Lost' THEN 1 ELSE 0 END), 0) AS LostCount,
                        ISNULL(SUM(CASE WHEN li.ItemStatus = 'Borrowed' AND li.DueAt < SYSDATETIME() THEN 1 ELSE 0 END), 0) AS OverdueCount,
                        MIN(CASE WHEN li.ItemStatus = 'Borrowed' THEN li.DueAt ELSE NULL END) AS NearestDueAt
                    FROM dbo.LoanItems li
                    WHERE li.LoanId = l.LoanId
                ) stats
                {whereClause}
                ORDER BY l.LoanId DESC
                OFFSET @Offset ROWS
                FETCH NEXT @PageSize ROWS ONLY;
                """;

            var items = (await connection.QueryAsync<LoanDTO>(sql, parameters)).ToList();

            return new PagedResult<LoanDTO>
            {
                Items = items,
                TotalItems = totalItems,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<LoanDetailDTO?> GetLoanDetailAsync(int loanId)
        {
            const string sql = """
                SELECT
                    l.*,
                    m.MemberCode,
                    m.FullName AS MemberFullName,
                    mt.TypeName AS MemberTypeName,
                    NULLIF(LTRIM(RTRIM(ISNULL(e.LastName, N'') + N' ' + ISNULL(e.FirstName, N''))), N'') AS EmployeeName,
                    ISNULL(stats.TotalItems, 0) AS TotalItems,
                    ISNULL(stats.BorrowedCount, 0) AS BorrowedCount,
                    ISNULL(stats.ReturnedCount, 0) AS ReturnedCount,
                    ISNULL(stats.LostCount, 0) AS LostCount,
                    ISNULL(stats.OverdueCount, 0) AS OverdueCount,
                    stats.NearestDueAt
                FROM dbo.Loans l
                INNER JOIN dbo.Members m ON l.MemberId = m.MemberId
                INNER JOIN dbo.MemberTypes mt ON m.MemberTypeId = mt.MemberTypeId
                LEFT JOIN dbo.Employees e ON l.EmployeeId = e.EmployeeId
                OUTER APPLY (
                    SELECT
                        COUNT(*) AS TotalItems,
                        ISNULL(SUM(CASE WHEN li.ItemStatus = 'Borrowed' THEN 1 ELSE 0 END), 0) AS BorrowedCount,
                        ISNULL(SUM(CASE WHEN li.ItemStatus = 'Returned' THEN 1 ELSE 0 END), 0) AS ReturnedCount,
                        ISNULL(SUM(CASE WHEN li.ItemStatus = 'Lost' THEN 1 ELSE 0 END), 0) AS LostCount,
                        ISNULL(SUM(CASE WHEN li.ItemStatus = 'Borrowed' AND li.DueAt < SYSDATETIME() THEN 1 ELSE 0 END), 0) AS OverdueCount,
                        MIN(CASE WHEN li.ItemStatus = 'Borrowed' THEN li.DueAt ELSE NULL END) AS NearestDueAt
                    FROM dbo.LoanItems li
                    WHERE li.LoanId = l.LoanId
                ) stats
                WHERE l.LoanId = @LoanId;

                SELECT
                    li.*,
                    l.LoanCode,
                    l.BorrowedAt,
                    l.MemberId,
                    m.MemberCode,
                    m.FullName AS MemberFullName,
                    bc.BookId,
                    b.Title AS BookTitle,
                    b.ISBN,
                    bc.Barcode,
                    loc.LocationName,
                    bc.CopyCondition AS CurrentCopyCondition
                FROM dbo.LoanItems li
                INNER JOIN dbo.Loans l ON li.LoanId = l.LoanId
                INNER JOIN dbo.Members m ON l.MemberId = m.MemberId
                INNER JOIN dbo.BookCopies bc ON li.BookCopyId = bc.BookCopyId
                INNER JOIN dbo.Books b ON bc.BookId = b.BookId
                LEFT JOIN dbo.Locations loc ON bc.LocationId = loc.LocationId
                WHERE li.LoanId = @LoanId
                ORDER BY li.LoanItemId;
                """;

            using var connection = _dbHelper.GetConnection();
            using var multi = await connection.QueryMultipleAsync(sql, new { LoanId = loanId });

            var loan = await multi.ReadSingleOrDefaultAsync<LoanDTO>();
            if (loan == null)
                return null;

            var items = (await multi.ReadAsync<LoanItemDTO>()).ToList();

            return new LoanDetailDTO
            {
                Loan = loan,
                Items = items
            };
        }

        public async Task<BorrowMemberSummaryDTO?> GetMemberBorrowSummaryAsync(int memberId)
        {
            const string sql = """
                SELECT
                    m.MemberId,
                    m.MemberCode,
                    m.FullName,
                    mt.TypeName AS MemberTypeName,
                    m.MemberStatus,
                    m.ExpiredAt,
                    mt.MaxActiveLoans,
                    mt.LoanPeriodDays,
                    mt.MaxRenewals,
                    mt.IsActive AS MemberTypeIsActive,
                    ISNULL((
                        SELECT COUNT(*)
                        FROM dbo.LoanItems li
                        INNER JOIN dbo.Loans l ON li.LoanId = l.LoanId
                        WHERE l.MemberId = m.MemberId
                          AND l.LoanStatus = 'Active'
                          AND li.ItemStatus = 'Borrowed'
                    ), 0) AS ActiveBorrowedCount,
                    ISNULL((
                        SELECT COUNT(*)
                        FROM dbo.LoanItems li
                        INNER JOIN dbo.Loans l ON li.LoanId = l.LoanId
                        WHERE l.MemberId = m.MemberId
                          AND l.LoanStatus = 'Active'
                          AND li.ItemStatus = 'Borrowed'
                          AND li.DueAt < SYSDATETIME()
                    ), 0) AS OverdueCount
                FROM dbo.Members m
                INNER JOIN dbo.MemberTypes mt ON m.MemberTypeId = mt.MemberTypeId
                WHERE m.MemberId = @MemberId;
                """;

            using var connection = _dbHelper.GetConnection();
            return await connection.QuerySingleOrDefaultAsync<BorrowMemberSummaryDTO>(
                sql, new { MemberId = memberId });
        }

        public async Task<BorrowMemberSummaryDTO?> GetMemberBorrowSummaryByCodeAsync(string memberCode)
        {
            const string sql = """
                SELECT TOP 1
                    m.MemberId,
                    m.MemberCode,
                    m.FullName,
                    mt.TypeName AS MemberTypeName,
                    m.MemberStatus,
                    m.ExpiredAt,
                    mt.MaxActiveLoans,
                    mt.LoanPeriodDays,
                    mt.MaxRenewals,
                    mt.IsActive AS MemberTypeIsActive,
                    ISNULL((
                        SELECT COUNT(*)
                        FROM dbo.LoanItems li
                        INNER JOIN dbo.Loans l ON li.LoanId = l.LoanId
                        WHERE l.MemberId = m.MemberId
                          AND l.LoanStatus = 'Active'
                          AND li.ItemStatus = 'Borrowed'
                    ), 0) AS ActiveBorrowedCount,
                    ISNULL((
                        SELECT COUNT(*)
                        FROM dbo.LoanItems li
                        INNER JOIN dbo.Loans l ON li.LoanId = l.LoanId
                        WHERE l.MemberId = m.MemberId
                          AND l.LoanStatus = 'Active'
                          AND li.ItemStatus = 'Borrowed'
                          AND li.DueAt < SYSDATETIME()
                    ), 0) AS OverdueCount
                FROM dbo.Members m
                INNER JOIN dbo.MemberTypes mt ON m.MemberTypeId = mt.MemberTypeId
                WHERE m.MemberCode = @MemberCode;
                """;

            using var connection = _dbHelper.GetConnection();
            return await connection.QuerySingleOrDefaultAsync<BorrowMemberSummaryDTO>(
                sql, new { MemberCode = memberCode.Trim() });
        }

        public async Task<PagedResult<LoanItemDTO>> GetBorrowedItemsAsync(
            string? keyword,
            int? memberId,
            bool onlyOverdue,
            int page,
            int pageSize)
        {
            using var connection = _dbHelper.GetConnection();

            var conditions = new List<string>
            {
                "l.LoanStatus = 'Active'",
                "li.ItemStatus = 'Borrowed'"
            };
            var parameters = new DynamicParameters();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                conditions.Add("""
                    (
                        bc.Barcode LIKE @Keyword
                        OR l.LoanCode LIKE @Keyword
                        OR m.MemberCode LIKE @Keyword
                        OR m.FullName LIKE @Keyword
                        OR b.Title LIKE @Keyword
                    )
                    """);
                parameters.Add("Keyword", $"%{keyword.Trim()}%");
            }

            if (memberId.HasValue)
            {
                conditions.Add("l.MemberId = @MemberId");
                parameters.Add("MemberId", memberId.Value);
            }

            if (onlyOverdue)
            {
                conditions.Add("li.DueAt < SYSDATETIME()");
            }

            var whereClause = "WHERE " + string.Join(" AND ", conditions);

            var countSql = $"""
                SELECT COUNT(*)
                FROM dbo.LoanItems li
                INNER JOIN dbo.Loans l ON li.LoanId = l.LoanId
                INNER JOIN dbo.Members m ON l.MemberId = m.MemberId
                INNER JOIN dbo.BookCopies bc ON li.BookCopyId = bc.BookCopyId
                INNER JOIN dbo.Books b ON bc.BookId = b.BookId
                {whereClause};
                """;

            var totalItems = await connection.ExecuteScalarAsync<int>(countSql, parameters);

            page = Math.Max(1, page);
            pageSize = Math.Clamp(pageSize, 1, 100);
            parameters.Add("Offset", (page - 1) * pageSize);
            parameters.Add("PageSize", pageSize);

            var sql = $"""
                SELECT
                    li.*,
                    l.LoanCode,
                    l.BorrowedAt,
                    l.MemberId,
                    m.MemberCode,
                    m.FullName AS MemberFullName,
                    bc.BookId,
                    b.Title AS BookTitle,
                    b.ISBN,
                    bc.Barcode,
                    loc.LocationName,
                    bc.CopyCondition AS CurrentCopyCondition
                FROM dbo.LoanItems li
                INNER JOIN dbo.Loans l ON li.LoanId = l.LoanId
                INNER JOIN dbo.Members m ON l.MemberId = m.MemberId
                INNER JOIN dbo.BookCopies bc ON li.BookCopyId = bc.BookCopyId
                INNER JOIN dbo.Books b ON bc.BookId = b.BookId
                LEFT JOIN dbo.Locations loc ON bc.LocationId = loc.LocationId
                {whereClause}
                ORDER BY li.DueAt ASC, li.LoanItemId DESC
                OFFSET @Offset ROWS
                FETCH NEXT @PageSize ROWS ONLY;
                """;

            var items = (await connection.QueryAsync<LoanItemDTO>(sql, parameters)).ToList();

            return new PagedResult<LoanItemDTO>
            {
                Items = items,
                TotalItems = totalItems,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<LoanItemDTO?> GetBorrowedItemByBarcodeAsync(string barcode)
        {
            const string sql = """
                SELECT TOP 1
                    li.*,
                    l.LoanCode,
                    l.BorrowedAt,
                    l.MemberId,
                    m.MemberCode,
                    m.FullName AS MemberFullName,
                    bc.BookId,
                    b.Title AS BookTitle,
                    b.ISBN,
                    bc.Barcode,
                    loc.LocationName,
                    bc.CopyCondition AS CurrentCopyCondition
                FROM dbo.LoanItems li
                INNER JOIN dbo.Loans l ON li.LoanId = l.LoanId
                INNER JOIN dbo.Members m ON l.MemberId = m.MemberId
                INNER JOIN dbo.BookCopies bc ON li.BookCopyId = bc.BookCopyId
                INNER JOIN dbo.Books b ON bc.BookId = b.BookId
                LEFT JOIN dbo.Locations loc ON bc.LocationId = loc.LocationId
                WHERE l.LoanStatus = 'Active'
                  AND li.ItemStatus = 'Borrowed'
                  AND bc.Barcode = @Barcode;
                """;

            using var connection = _dbHelper.GetConnection();
            return await connection.QuerySingleOrDefaultAsync<LoanItemDTO>(
                sql, new { Barcode = barcode.Trim() });
        }

        public async Task<LoanItemDTO?> GetLoanItemAsync(int loanItemId)
        {
            const string sql = """
                SELECT
                    li.*,
                    l.LoanCode,
                    l.BorrowedAt,
                    l.MemberId,
                    m.MemberCode,
                    m.FullName AS MemberFullName,
                    bc.BookId,
                    b.Title AS BookTitle,
                    b.ISBN,
                    bc.Barcode,
                    loc.LocationName,
                    bc.CopyCondition AS CurrentCopyCondition
                FROM dbo.LoanItems li
                INNER JOIN dbo.Loans l ON li.LoanId = l.LoanId
                INNER JOIN dbo.Members m ON l.MemberId = m.MemberId
                INNER JOIN dbo.BookCopies bc ON li.BookCopyId = bc.BookCopyId
                INNER JOIN dbo.Books b ON bc.BookId = b.BookId
                LEFT JOIN dbo.Locations loc ON bc.LocationId = loc.LocationId
                WHERE li.LoanItemId = @LoanItemId;
                """;

            using var connection = _dbHelper.GetConnection();
            return await connection.QuerySingleOrDefaultAsync<LoanItemDTO>(
                sql, new { LoanItemId = loanItemId });
        }

        public async Task<(int LoanId, string LoanCode)> CreateLoanAsync(
            int memberId,
            int? employeeId,
            DateTime dueAt,
            string? notes,
            IEnumerable<int> bookCopyIds)
        {
            var copyIds = bookCopyIds.Distinct().ToList();
            if (copyIds.Count == 0)
                throw new Exception("Vui lòng chọn ít nhất một bản sao sách để mượn.");

            using var connection = _dbHelper.GetConnection();
            connection.Open();
            using var transaction = connection.BeginTransaction();

            try
            {
                const string nextCodeSql = """
                    SELECT ISNULL(
                        MAX(TRY_CAST(SUBSTRING(LoanCode, 3, 28) AS INT)),
                        0
                    ) + 1
                    FROM dbo.Loans WITH (UPDLOCK, HOLDLOCK)
                    WHERE LEFT(LoanCode, 2) = 'LN'
                      AND TRY_CAST(SUBSTRING(LoanCode, 3, 28) AS INT) IS NOT NULL;
                    """;

                var nextNumber = await connection.ExecuteScalarAsync<int>(nextCodeSql, transaction: transaction);
                var loanCode = $"LN{nextNumber:D6}";

                const string insertLoanSql = """
                    INSERT INTO dbo.Loans (LoanCode, MemberId, EmployeeId, BorrowedAt, LoanStatus, Notes)
                    OUTPUT INSERTED.LoanId
                    VALUES (@LoanCode, @MemberId, @EmployeeId, SYSDATETIME(), 'Active', @Notes);
                    """;

                var loanId = await connection.ExecuteScalarAsync<int>(
                    insertLoanSql,
                    new
                    {
                        LoanCode = loanCode,
                        MemberId = memberId,
                        EmployeeId = employeeId,
                        Notes = notes
                    },
                    transaction);

                const string markCopyOnLoanSql = """
                    UPDATE dbo.BookCopies
                    SET CopyStatus = 'OnLoan', UpdatedAt = SYSDATETIME()
                    WHERE BookCopyId = @BookCopyId
                      AND CopyStatus = 'Available';
                    """;

                const string insertItemSql = """
                    INSERT INTO dbo.LoanItems (LoanId, BookCopyId, DueAt, ReturnedAt, ItemStatus, ReturnCondition, Notes)
                    VALUES (@LoanId, @BookCopyId, @DueAt, NULL, 'Borrowed', NULL, NULL);
                    """;

                foreach (var copyId in copyIds)
                {
                    var updated = await connection.ExecuteAsync(
                        markCopyOnLoanSql,
                        new { BookCopyId = copyId },
                        transaction);

                    if (updated == 0)
                    {
                        throw new Exception($"Bản sao #{copyId} hiện không còn ở trạng thái có sẵn để cho mượn.");
                    }

                    await connection.ExecuteAsync(
                        insertItemSql,
                        new
                        {
                            LoanId = loanId,
                            BookCopyId = copyId,
                            DueAt = dueAt
                        },
                        transaction);
                }

                transaction.Commit();
                return (loanId, loanCode);
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public async Task<int> ReturnItemsAsync(IEnumerable<ReturnItemInput> items)
        {
            var itemList = items.ToList();
            if (itemList.Count == 0)
                return 0;

            using var connection = _dbHelper.GetConnection();
            connection.Open();
            using var transaction = connection.BeginTransaction();

            try
            {
                var affectedLoanIds = new HashSet<int>();
                var processedCount = 0;

                const string getItemSql = """
                    SELECT LoanItemId, LoanId, BookCopyId, ItemStatus
                    FROM dbo.LoanItems WITH (UPDLOCK)
                    WHERE LoanItemId = @LoanItemId;
                    """;

                const string updateLoanItemSql = """
                    UPDATE dbo.LoanItems
                    SET
                        ReturnedAt = SYSDATETIME(),
                        ItemStatus = @ItemStatus,
                        ReturnCondition = @ReturnCondition,
                        Notes = @Notes
                    WHERE LoanItemId = @LoanItemId
                      AND ItemStatus = 'Borrowed';
                    """;

                const string updateCopyReturnedSql = """
                    UPDATE dbo.BookCopies
                    SET
                        CopyStatus = 'Available',
                        CopyCondition = @ReturnCondition,
                        UpdatedAt = SYSDATETIME()
                    WHERE BookCopyId = @BookCopyId;
                    """;

                const string updateCopyLostSql = """
                    UPDATE dbo.BookCopies
                    SET
                        CopyStatus = 'Lost',
                        UpdatedAt = SYSDATETIME()
                    WHERE BookCopyId = @BookCopyId;
                    """;

                foreach (var item in itemList)
                {
                    var existing = await connection.QuerySingleOrDefaultAsync<dynamic>(
                        getItemSql,
                        new { item.LoanItemId },
                        transaction);

                    if (existing == null || (string)existing.ItemStatus != "Borrowed")
                        continue;

                    var updated = await connection.ExecuteAsync(
                        updateLoanItemSql,
                        new
                        {
                            item.LoanItemId,
                            item.ItemStatus,
                            ReturnCondition = item.ItemStatus == "Returned" ? item.ReturnCondition : null,
                            item.Notes
                        },
                        transaction);

                    if (updated == 0)
                        continue;

                    if (item.ItemStatus == "Returned")
                    {
                        await connection.ExecuteAsync(
                            updateCopyReturnedSql,
                            new
                            {
                                BookCopyId = (int)existing.BookCopyId,
                                item.ReturnCondition
                            },
                            transaction);
                    }
                    else
                    {
                        await connection.ExecuteAsync(
                            updateCopyLostSql,
                            new { BookCopyId = (int)existing.BookCopyId },
                            transaction);
                    }

                    affectedLoanIds.Add((int)existing.LoanId);
                    processedCount++;
                }

                if (affectedLoanIds.Count > 0)
                {
                    const string completeLoanSql = """
                        UPDATE dbo.Loans
                        SET LoanStatus = 'Completed'
                        WHERE LoanId IN @LoanIds
                          AND LoanStatus = 'Active'
                          AND NOT EXISTS (
                              SELECT 1
                              FROM dbo.LoanItems li
                              WHERE li.LoanId = Loans.LoanId
                                AND li.ItemStatus = 'Borrowed'
                          );
                        """;

                    await connection.ExecuteAsync(
                        completeLoanSql,
                        new { LoanIds = affectedLoanIds.ToArray() },
                        transaction);
                }

                transaction.Commit();
                return processedCount;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public async Task<bool> RenewLoanItemAsync(int loanItemId, int additionalDays, string renewalNote)
        {
            const string sql = """
                UPDATE dbo.LoanItems
                SET
                    DueAt = DATEADD(DAY, @AdditionalDays, DueAt),
                    Notes = CASE
                        WHEN Notes IS NULL OR LTRIM(RTRIM(Notes)) = N'' THEN @RenewalNote
                        ELSE Notes + N' | ' + @RenewalNote
                    END
                WHERE LoanItemId = @LoanItemId
                  AND ItemStatus = 'Borrowed';
                """;

            using var connection = _dbHelper.GetConnection();
            var affected = await connection.ExecuteAsync(
                sql,
                new
                {
                    LoanItemId = loanItemId,
                    AdditionalDays = additionalDays,
                    RenewalNote = renewalNote
                });

            return affected > 0;
        }

        public async Task<bool> CancelLoanAsync(int loanId, string reason)
        {
            using var connection = _dbHelper.GetConnection();
            connection.Open();
            using var transaction = connection.BeginTransaction();

            try
            {
                const string checkSql = """
                    SELECT COUNT(*)
                    FROM dbo.LoanItems
                    WHERE LoanId = @LoanId
                      AND ItemStatus <> 'Borrowed';
                    """;

                var nonBorrowedCount = await connection.ExecuteScalarAsync<int>(
                    checkSql, new { LoanId = loanId }, transaction);

                if (nonBorrowedCount > 0)
                {
                    throw new Exception("Phiếu mượn đã có sách được trả hoặc báo mất, không thể hủy.");
                }

                const string restoreCopiesSql = """
                    UPDATE bc
                    SET bc.CopyStatus = 'Available', bc.UpdatedAt = SYSDATETIME()
                    FROM dbo.BookCopies bc
                    INNER JOIN dbo.LoanItems li ON bc.BookCopyId = li.BookCopyId
                    WHERE li.LoanId = @LoanId
                      AND li.ItemStatus = 'Borrowed';
                    """;

                await connection.ExecuteAsync(restoreCopiesSql, new { LoanId = loanId }, transaction);

                const string closeItemsSql = """
                    UPDATE dbo.LoanItems
                    SET
                        ItemStatus = 'Returned',
                        ReturnedAt = SYSDATETIME(),
                        Notes = @ItemNote
                    WHERE LoanId = @LoanId
                      AND ItemStatus = 'Borrowed';
                    """;

                await connection.ExecuteAsync(
                    closeItemsSql,
                    new { LoanId = loanId, ItemNote = $"Hủy phiếu: {reason}" },
                    transaction);

                const string cancelLoanSql = """
                    UPDATE dbo.Loans
                    SET
                        LoanStatus = 'Cancelled',
                        Notes = CASE
                            WHEN Notes IS NULL OR LTRIM(RTRIM(Notes)) = N'' THEN @LoanNote
                            ELSE Notes + N' | ' + @LoanNote
                        END
                    WHERE LoanId = @LoanId
                      AND LoanStatus = 'Active';
                    """;

                var affected = await connection.ExecuteAsync(
                    cancelLoanSql,
                    new { LoanId = loanId, LoanNote = $"Đã hủy: {reason}" },
                    transaction);

                if (affected == 0)
                {
                    transaction.Rollback();
                    return false;
                }

                transaction.Commit();
                return true;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
    }
}
