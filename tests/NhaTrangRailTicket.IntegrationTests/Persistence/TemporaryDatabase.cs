using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using NhaTrangRailTicket.Infrastructure.Persistence;

namespace NhaTrangRailTicket.IntegrationTests.Persistence;

public sealed class TemporaryDatabase : IAsyncDisposable
{
    private readonly string _name = $"NTRT_Test_{Guid.NewGuid():N}";
    private readonly string _serverConnectionString;

    private TemporaryDatabase()
    {
        _serverConnectionString = new SqlConnectionStringBuilder(
            Environment.GetEnvironmentVariable(SqlServerFactAttribute.ConnectionStringVariable))
        {
            InitialCatalog = "master",
            Pooling = false
        }.ConnectionString;
        ConnectionString = new SqlConnectionStringBuilder(_serverConnectionString) { InitialCatalog = _name }.ConnectionString;
    }

    public string ConnectionString { get; }

    public static async Task<TemporaryDatabase> CreateFromScriptAsync(string script)
    {
        var database = new TemporaryDatabase();
        await ExecuteAsync(database._serverConnectionString, $"CREATE DATABASE [{database._name}]");
        await ExecuteAsync(database.ConnectionString, script);
        return database;
    }

    public static async Task<TemporaryDatabase> CreateFromMigrationsAsync()
    {
        var database = new TemporaryDatabase();
        await using var context = database.CreateContext();
        await context.Database.MigrateAsync();
        return database;
    }

    public AppDbContext CreateContext() =>
        new(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(ConnectionString).Options);

    public async Task<string[]> QueryLinesAsync(string query)
    {
        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand(query, connection);
        await using var reader = await command.ExecuteReaderAsync();

        var lines = new List<string>();
        while (await reader.ReadAsync())
        {
            lines.Add(string.Join(" | ", Enumerable.Range(0, reader.FieldCount).Select(index => $"{reader.GetName(index)}={reader.GetValue(index)}")));
        }

        return [.. lines];
    }

    public async ValueTask DisposeAsync() =>
        await ExecuteAsync(
            _serverConnectionString,
            $"ALTER DATABASE [{_name}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [{_name}]");

    private static async Task ExecuteAsync(string connectionString, string sql)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand(sql, connection);
        await command.ExecuteNonQueryAsync();
    }
}
