namespace NhaTrangRailTicket.IntegrationTests.Persistence;

public sealed class SqlServerFactAttribute : FactAttribute
{
    public const string ConnectionStringVariable = "NTRT_TEST_SQLSERVER";

    public SqlServerFactAttribute()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(ConnectionStringVariable)))
        {
            Skip = $"Can bien moi truong {ConnectionStringVariable} tro toi SQL Server.";
        }
    }
}
