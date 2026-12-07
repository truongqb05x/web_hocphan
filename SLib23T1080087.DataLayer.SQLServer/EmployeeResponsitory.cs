using Dapper;
using SLib23T1080087.DataLayer.Interfaces;
using SLib23T1080087.Models.DTOs;
using SLib23T1080087.Models.InputModels;

namespace SLib23T1080087.DataLayer.SQLServer
{
    public class EmployeeResponsitory : IEmployeeResponsitory
    {
        private readonly DbHelper _dbHelper;

        private class EmployeeQueryResult : EmployeeDTO
        {
            public string? RolesText { get; set; }
        }

        public EmployeeResponsitory(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        private const string SelectColumns = @"
            e.EmployeeId,
            e.FirstName,
            e.LastName,
            e.DateOfBirth,
            e.Email,
            e.Phone,
            e.Address,
            e.IsWorking,
            STRING_AGG(er.Role, ',') AS RolesText";

        private const string FromAndJoin = @"
            FROM Employees e
            LEFT JOIN EmployeeRole er ON e.EmployeeId = er.EmployeeId";

        public async Task<PagedResult<EmployeeDTO>> SearchAsync(
            EmployeeFilterInput filter)
        {
            using var connection = _dbHelper.GetConnection();

            var where = @"
                WHERE
                    (@Keyword IS NULL
                     OR e.FirstName LIKE @Keyword
                     OR e.LastName LIKE @Keyword
                     OR CONCAT(e.LastName, N' ', e.FirstName) LIKE @Keyword)
                    AND (@IsWorking IS NULL OR e.IsWorking = @IsWorking)
                    AND (
                        @Role IS NULL
                        OR EXISTS (
                            SELECT 1
                            FROM EmployeeRole er2
                            WHERE er2.EmployeeId = e.EmployeeId
                              AND er2.Role = @Role
                        )
                    )";

            var parameters = new
            {
                Keyword = string.IsNullOrWhiteSpace(filter.Keyword)
                    ? null
                    : $"%{filter.Keyword.Trim()}%",

                Role = string.IsNullOrWhiteSpace(filter.Role)
                    ? null
                    : filter.Role.Trim(),

                IsWorking = filter.IsWorking,

                Offset = (filter.Page - 1) * filter.PageSize,
                filter.PageSize
            };

            var totalItems = await connection.ExecuteScalarAsync<int>(
                $@"SELECT COUNT(*)
                   FROM Employees e
                   {where}",
                parameters);

            var sql = $@"
                SELECT
                    {SelectColumns}
                {FromAndJoin}
                {where}
                GROUP BY
                    e.EmployeeId,
                    e.FirstName,
                    e.LastName,
                    e.DateOfBirth,
                    e.Email,
                    e.Phone,
                    e.Address,
                    e.IsWorking
                ORDER BY e.EmployeeId DESC
                OFFSET @Offset ROWS
                FETCH NEXT @PageSize ROWS ONLY;";

            var items = (await connection.QueryAsync<EmployeeDTO, string?, EmployeeDTO>(
                sql,
                (employee, rolesText) =>
                {
                    employee.Roles = string.IsNullOrWhiteSpace(rolesText)
                        ? new List<string>()
                        : rolesText.Split(',', StringSplitOptions.RemoveEmptyEntries)
                            .ToList();

                    return employee;
                },
                parameters,
                splitOn: "RolesText"
            )).ToList();

            return new PagedResult<EmployeeDTO>
            {
                Items = items,
                TotalItems = totalItems,
                Page = filter.Page,
                PageSize = filter.PageSize
            };
        }

        public async Task<EmployeeDTO?> GetAsync(int employeeId)
        {
            using var connection = _dbHelper.GetConnection();

            var sql = $@"
        SELECT
            {SelectColumns}
        {FromAndJoin}
        WHERE e.EmployeeId = @EmployeeId
        GROUP BY
            e.EmployeeId,
            e.FirstName,
            e.LastName,
            e.DateOfBirth,
            e.Email,
            e.Phone,
            e.Address,
            e.IsWorking;";

            var result = await connection.QuerySingleOrDefaultAsync<EmployeeQueryResult>(
                sql,
                new { EmployeeId = employeeId }
            );

            if (result == null)
                return null;

            result.Roles = string.IsNullOrWhiteSpace(result.RolesText)
                ? new List<string>()
                : result.RolesText.Split(
                    ',',
                    StringSplitOptions.RemoveEmptyEntries
                ).ToList();

            return result;
        }

        public async Task<int> AddAsync(
    EmployeeInput input,
    string passwordHash)
        {
            using var connection = _dbHelper.GetConnection();
            connection.Open();

            using var transaction = connection.BeginTransaction();

            try
            {
                const string sql = @"
            INSERT INTO Employees
            (
                FirstName,
                LastName,
                DateOfBirth,
                Email,
                Phone,
                Address,
                [Password],
                IsWorking
            )
            VALUES
            (
                @FirstName,
                @LastName,
                @DateOfBirth,
                @Email,
                @Phone,
                @Address,
                @PasswordHash,
                @IsWorking
            );

            SELECT CAST(SCOPE_IDENTITY() AS INT);";

                var employeeId = await connection.ExecuteScalarAsync<int>(
                    sql,
                    new
                    {
                        input.FirstName,
                        input.LastName,
                        input.DateOfBirth,
                        input.Email,
                        input.Phone,
                        input.Address,
                        PasswordHash = passwordHash,
                        input.IsWorking
                    },
                    transaction);

                const string insertRoleSql = @"
            INSERT INTO EmployeeRole (EmployeeId, Role)
            VALUES (@EmployeeId, @Role);";

                foreach (var role in input.Roles.Distinct())
                {
                    await connection.ExecuteAsync(
                        insertRoleSql,
                        new { EmployeeId = employeeId, Role = role },
                        transaction);
                }

                transaction.Commit();
                return employeeId;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public async Task<bool> UpdateAsync(EmployeeInput input)
        {
            using var connection = _dbHelper.GetConnection();
            connection.Open();

            using var transaction = connection.BeginTransaction();

            try
            {
                const string updateSql = @"
                    UPDATE Employees
                    SET
                        FirstName = @FirstName,
                        LastName = @LastName,
                        DateOfBirth = @DateOfBirth,
                        Email = @Email,
                        Phone = @Phone,
                        Address = @Address,
                        IsWorking = @IsWorking
                    WHERE EmployeeId = @EmployeeId;";

                var affectedRows = await connection.ExecuteAsync(
                    updateSql, input, transaction);

                if (affectedRows == 0)
                {
                    transaction.Rollback();
                    return false;
                }

                await connection.ExecuteAsync(
                    "DELETE FROM EmployeeRole WHERE EmployeeId = @EmployeeId",
                    new { input.EmployeeId },
                    transaction);

                const string insertRoleSql = @"
                    INSERT INTO EmployeeRole (EmployeeId, Role)
                    VALUES (@EmployeeId, @Role);";

                foreach (var role in input.Roles.Distinct())
                {
                    await connection.ExecuteAsync(
                        insertRoleSql,
                        new { input.EmployeeId, Role = role },
                        transaction);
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

        public async Task<EmployeeDeleteInfo?> GetDeleteInfoAsync(int employeeId)
        {
            using var connection = _dbHelper.GetConnection();

            const string sql = @"
                SELECT
                    e.EmployeeId,
                    CONCAT(e.LastName, N' ', e.FirstName) AS FullName,
                    (
                        SELECT COUNT(*)
                        FROM Loans l
                        WHERE l.EmployeeId = e.EmployeeId
                    ) AS LoanCount
                FROM Employees e
                WHERE e.EmployeeId = @EmployeeId;";

            return await connection.QuerySingleOrDefaultAsync<EmployeeDeleteInfo>(
                sql, new { EmployeeId = employeeId });
        }

        public async Task<bool> DeleteAsync(int employeeId)
        {
            using var connection = _dbHelper.GetConnection();
            connection.Open();

            using var transaction = connection.BeginTransaction();

            try
            {
                // Kiểm tra lại trong transaction để tránh xóa nhân viên
                // đã được sử dụng trong Loans.
                const string checkSql = @"
                    SELECT COUNT(*)
                    FROM Loans
                    WHERE EmployeeId = @EmployeeId;";

                var loanCount = await connection.ExecuteScalarAsync<int>(
                    checkSql, new { EmployeeId = employeeId }, transaction);

                if (loanCount > 0)
                {
                    transaction.Rollback();
                    return false;
                }

                await connection.ExecuteAsync(
                    "DELETE FROM EmployeeRole WHERE EmployeeId = @EmployeeId",
                    new { EmployeeId = employeeId },
                    transaction);

                var affectedRows = await connection.ExecuteAsync(
                    "DELETE FROM Employees WHERE EmployeeId = @EmployeeId",
                    new { EmployeeId = employeeId },
                    transaction);

                transaction.Commit();
                return affectedRows > 0;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public async Task<EmployeeCredentialDTO?> GetForLoginAsync(string email)
        {
            using var connection = _dbHelper.GetConnection();

            const string sql = @"
        SELECT
            e.EmployeeId,
            e.FirstName,
            e.LastName,
            e.Email,
            e.[Password] AS PasswordHash,
            e.IsWorking,
            er.Role
        FROM Employees e
        LEFT JOIN EmployeeRole er
            ON e.EmployeeId = er.EmployeeId
        WHERE e.Email = @Email;";

            var employees = await connection.QueryAsync<
                EmployeeCredentialDTO, string?, EmployeeCredentialDTO>(
                sql,
                (employee, role) =>
                {
                    if (!string.IsNullOrWhiteSpace(role) &&
                        !employee.Roles.Contains(role))
                    {
                        employee.Roles.Add(role);
                    }

                    return employee;
                },
                new { Email = email },
                splitOn: "Role");

            return employees.FirstOrDefault();
        }
    }
}