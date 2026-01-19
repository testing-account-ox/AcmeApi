using Microsoft.Data.Sqlite;

namespace AcmeApi.Storage;

public sealed class AppDb
{
    public SqliteConnection Conn { get; }

    public AppDb()
    {
        Conn = new SqliteConnection("Data Source=:memory:");
        Conn.Open();

        using var cmd = Conn.CreateCommand();
        cmd.CommandText = @"
CREATE TABLE customers(id INTEGER PRIMARY KEY, name TEXT, email TEXT);
CREATE TABLE notes(id INTEGER PRIMARY KEY, userId TEXT, note TEXT);

INSERT INTO customers(name,email) VALUES ('Alice','alice@acme.test');
INSERT INTO customers(name,email) VALUES ('Bob','bob@acme.test');
";
        cmd.ExecuteNonQuery();
    }
}
