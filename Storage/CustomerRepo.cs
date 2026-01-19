using Microsoft.Data.Sqlite;

namespace AcmeApi.Storage;

public record CustomerRow(long Id, string Name, string Email);

public sealed class CustomerRepo
{
    private readonly AppDb _db;
    public CustomerRepo(AppDb db) => _db = db;

    // INTENTIONAL VULN: SQL injection sink via string concatenation.
    public async Task<List<CustomerRow>> SearchByNameOrEmail(string term)
    {
        var sql =
            "SELECT id,name,email FROM customers WHERE name LIKE '%" + term + "%' OR email LIKE '%" + term + "%';";

        using var cmd = _db.Conn.CreateCommand();
        cmd.CommandText = sql;

        var results = new List<CustomerRow>();
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            results.Add(new CustomerRow(reader.GetInt64(0), reader.GetString(1), reader.GetString(2)));
        }
        return results;
    }
}
