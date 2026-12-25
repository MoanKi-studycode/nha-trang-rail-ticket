namespace NhaTrangRailTicket.IntegrationTests.Persistence;

public class SchemaMatchesPdmTests
{
    private const string MigrationHistoryTable = "__EFMigrationsHistory";

    private static readonly Dictionary<string, string> CatalogQueries = new()
    {
        ["Columns"] = $"""
            SELECT t.name AS TableName, c.column_id, c.name, y.name AS TypeName, c.max_length, c.precision, c.scale,
                   c.is_nullable, c.is_identity, c.is_computed, c.collation_name, i.seed_value, i.increment_value
            FROM sys.columns c
            JOIN sys.tables t ON t.object_id = c.object_id
            JOIN sys.types y ON y.user_type_id = c.user_type_id
            LEFT JOIN sys.identity_columns i ON i.object_id = c.object_id AND i.column_id = c.column_id
            WHERE t.name <> '{MigrationHistoryTable}'
            ORDER BY t.name, c.column_id
            """,
        ["CheckConstraints"] = """
            SELECT OBJECT_NAME(parent_object_id) AS TableName, name, definition, is_disabled, is_not_trusted
            FROM sys.check_constraints
            ORDER BY name
            """,
        ["DefaultConstraints"] = """
            SELECT OBJECT_NAME(parent_object_id) AS TableName, COL_NAME(parent_object_id, parent_column_id) AS ColumnName, name, definition
            FROM sys.default_constraints
            ORDER BY name
            """,
        ["Indexes"] = $"""
            SELECT t.name AS TableName, i.name, i.type_desc, i.is_unique, i.is_primary_key, i.is_unique_constraint,
                   i.has_filter, i.filter_definition, ic.key_ordinal, COL_NAME(ic.object_id, ic.column_id) AS ColumnName,
                   ic.is_descending_key, ic.is_included_column
            FROM sys.indexes i
            JOIN sys.tables t ON t.object_id = i.object_id
            JOIN sys.index_columns ic ON ic.object_id = i.object_id AND ic.index_id = i.index_id
            WHERE t.name <> '{MigrationHistoryTable}'
            ORDER BY t.name, i.name, ic.key_ordinal
            """,
        ["ForeignKeys"] = """
            SELECT f.name, OBJECT_NAME(f.parent_object_id) AS TableName, COL_NAME(k.parent_object_id, k.parent_column_id) AS ColumnName,
                   OBJECT_NAME(f.referenced_object_id) AS ReferencedTable, COL_NAME(k.referenced_object_id, k.referenced_column_id) AS ReferencedColumn,
                   f.delete_referential_action_desc, f.update_referential_action_desc
            FROM sys.foreign_keys f
            JOIN sys.foreign_key_columns k ON k.constraint_object_id = f.object_id
            ORDER BY f.name, k.constraint_column_id
            """,
        ["OtherObjects"] = $"""
            SELECT name, type_desc
            FROM sys.objects
            WHERE is_ms_shipped = 0 AND name <> '{MigrationHistoryTable}'
              AND parent_object_id <> ISNULL(OBJECT_ID('{MigrationHistoryTable}'), -1)
            ORDER BY type_desc, name
            """
    };

    [SqlServerFact]
    public async Task Migrated_database_is_identical_to_locked_pdm()
    {
        await using var pdm = await TemporaryDatabase.CreateFromScriptAsync(await File.ReadAllTextAsync(FindPdmFile()));
        await using var migrated = await TemporaryDatabase.CreateFromMigrationsAsync();

        foreach (var (name, query) in CatalogQueries)
        {
            var expected = await pdm.QueryLinesAsync(query);
            var actual = await migrated.QueryLinesAsync(query);

            Assert.NotEmpty(expected);
            Assert.True(
                expected.SequenceEqual(actual),
                $"{name}{Environment.NewLine}Thieu:{Environment.NewLine}{Join(expected.Except(actual))}{Environment.NewLine}Thua:{Environment.NewLine}{Join(actual.Except(expected))}");
        }
    }

    private static string Join(IEnumerable<string> lines) => string.Join(Environment.NewLine, lines);

    private static string FindPdmFile()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            var file = Path.Combine(directory.FullName, "docs", "database", "pdm_nhatrangrailticket.sql");
            if (File.Exists(file))
            {
                return file;
            }
        }

        throw new FileNotFoundException("pdm_nhatrangrailticket.sql");
    }
}
