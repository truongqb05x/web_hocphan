
using Dapper;

using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using SLib23T1080087.Models.Entities;

const string connectionString =
    "Server=localhost;Database=LibraryManagementDB;Trusted_Connection=True;TrustServerCertificate=True;";

var passwordHasher = new PasswordHasher<Employee>();

using var connection = new SqlConnection(connectionString);
await connection.OpenAsync();

using var transaction = connection.BeginTransaction();

try
{
    var employees = await connection.QueryAsync<EmployeePassword>(
        @"
        SELECT EmployeeId, [Password]
        FROM Employees
        WHERE [Password] IS NOT NULL
          AND [Password] <> '';
        ",
        transaction: transaction
    );

    int converted = 0;
    int skipped = 0;

    foreach (var item in employees)
    {
        // Không xử lý tài khoản đã có định dạng PasswordHasher.
        if (item.Password!.StartsWith("AQAAAA"))
        {
            skipped++;
            continue;
        }

        var employee = new Employee
        {
            EmployeeId = item.EmployeeId
        };

        string passwordHash = passwordHasher.HashPassword(
            employee,
            item.Password
        );

        await connection.ExecuteAsync(
            @"
            UPDATE Employees
            SET [Password] = @PasswordHash
            WHERE EmployeeId = @EmployeeId;
            ",
            new
            {
                item.EmployeeId,
                PasswordHash = passwordHash
            },
            transaction
        );

        converted++;
    }

    transaction.Commit();

    Console.WriteLine("Chuyển đổi hoàn tất!");
    Console.WriteLine($"Số tài khoản đã chuyển: {converted}");
    Console.WriteLine($"Số tài khoản bỏ qua: {skipped}");
}
catch (Exception ex)
{
    transaction.Rollback();

    Console.WriteLine("Chuyển đổi thất bại!");
    Console.WriteLine(ex.Message);
}

public class EmployeePassword
{
    public int EmployeeId { get; set; }

    public string? Password { get; set; }
}
