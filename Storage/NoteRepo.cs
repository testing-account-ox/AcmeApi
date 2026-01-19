using Microsoft.Data.Sqlite;

namespace AcmeApi.Storage;

public sealed class NoteRepo
{
    private readonly AppDb _db;
    public NoteRepo(AppDb db) => _db = db;

    public async Task InsertNote(string userId, string note)
    {
        // safe insert
        using var cmd = _db.Conn.CreateCommand();
        cmd.CommandText = "INSERT INTO notes(userId,note) VALUES ($u,$n)";
        cmd.Parameters.AddWithValue("$u", userId);
        cmd.Parameters.AddWithValue("$n", note);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task<string> GetLatestNote(string userId)
    {
        using var cmd = _db.Conn.CreateCommand();
        cmd.CommandText = "SELECT note FROM notes WHERE userId=$u ORDER BY id DESC LIMIT 1";
        cmd.Parameters.AddWithValue("$u", userId);
        var r = await cmd.ExecuteScalarAsync();
        return r?.ToString() ?? "";
    }

    // INTENTIONAL VULN: second-order SQL injection sink (concatenation from stored note)
    public async Task<Dictionary<string, object>> ReportContains(string note)
    {
        using var cmd = _db.Conn.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM notes WHERE note LIKE '%" + note + "%'";
        var cnt = (long)(await cmd.ExecuteScalarAsync() ?? 0L);
        return new Dictionary<string, object> { { "count", cnt } };
    }
}
