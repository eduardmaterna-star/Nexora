using Microsoft.Data.Sqlite;
using Nexora.Core.Operations;

namespace Nexora.Storage.History;

/// <summary>SQLite-backed local history. Stores summaries only, never exception details or system data.</summary>
public sealed class SqliteOperationHistoryRepository : IOperationHistoryRepository
{
    private const int MaxOperationIdLength = 128;
    private const int MaxMessageLength = 1000;
    private readonly string _connectionString;

    public SqliteOperationHistoryRepository(string databasePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(databasePath);
        var fullPath = Path.GetFullPath(databasePath);
        var directory = Path.GetDirectoryName(fullPath);
        if (string.IsNullOrWhiteSpace(directory))
            throw new ArgumentException("Database path must include a parent directory.", nameof(databasePath));

        Directory.CreateDirectory(directory);
        var builder = new SqliteConnectionStringBuilder
        {
            DataSource = fullPath,
            Mode = SqliteOpenMode.ReadWriteCreate,
            Cache = SqliteCacheMode.Shared,
            Pooling = true
        };
        _connectionString = builder.ToString();
    }

    public async Task AddAsync(OperationHistoryEntry entry, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entry);
        Validate(entry);

        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
        await EnsureSchemaAsync(connection, cancellationToken).ConfigureAwait(false);

        await using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO operation_history (operation_id, status, message, started_utc, finished_utc, duration_ms)
            VALUES ($operationId, $status, $message, $startedUtc, $finishedUtc, $durationMs);
            """;
        command.Parameters.AddWithValue("$operationId", entry.OperationId);
        command.Parameters.AddWithValue("$status", entry.Status.ToString());
        command.Parameters.AddWithValue("$message", entry.Message);
        command.Parameters.AddWithValue("$startedUtc", entry.StartedAt.ToUniversalTime().ToString("O"));
        command.Parameters.AddWithValue("$finishedUtc", entry.FinishedAt.ToUniversalTime().ToString("O"));
        command.Parameters.AddWithValue("$durationMs", Math.Max(0, (long)entry.Duration.TotalMilliseconds));
        await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task<IReadOnlyList<OperationHistoryEntry>> GetRecentAsync(
        int limit = 100,
        CancellationToken cancellationToken = default)
    {
        if (limit is < 1 or > 1000)
            throw new ArgumentOutOfRangeException(nameof(limit), "Limit must be between 1 and 1000.");

        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
        await EnsureSchemaAsync(connection, cancellationToken).ConfigureAwait(false);

        await using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT operation_id, status, message, started_utc, finished_utc
            FROM operation_history
            ORDER BY id DESC
            LIMIT $limit;
            """;
        command.Parameters.AddWithValue("$limit", limit);

        var entries = new List<OperationHistoryEntry>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
        while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
        {
            if (!Enum.TryParse<OperationStatus>(reader.GetString(1), ignoreCase: false, out var status))
                continue; // Ignore unknown future statuses instead of crashing history view.

            entries.Add(new OperationHistoryEntry(
                reader.GetString(0),
                status,
                reader.GetString(2),
                DateTimeOffset.Parse(reader.GetString(3), System.Globalization.CultureInfo.InvariantCulture),
                DateTimeOffset.Parse(reader.GetString(4), System.Globalization.CultureInfo.InvariantCulture)));
        }
        return entries;
    }

    private static async Task EnsureSchemaAsync(SqliteConnection connection, CancellationToken cancellationToken)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = """
            PRAGMA journal_mode = WAL;
            PRAGMA busy_timeout = 5000;
            CREATE TABLE IF NOT EXISTS operation_history (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                operation_id TEXT NOT NULL,
                status TEXT NOT NULL,
                message TEXT NOT NULL,
                started_utc TEXT NOT NULL,
                finished_utc TEXT NOT NULL,
                duration_ms INTEGER NOT NULL CHECK (duration_ms >= 0)
            );
            CREATE INDEX IF NOT EXISTS idx_operation_history_started
                ON operation_history (id DESC);
            """;
        await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    private static void Validate(OperationHistoryEntry entry)
    {
        if (string.IsNullOrWhiteSpace(entry.OperationId) || entry.OperationId.Length > MaxOperationIdLength)
            throw new ArgumentException("Operation ID must be non-empty and at most 128 characters.", nameof(entry));
        if (entry.Message is null || entry.Message.Length > MaxMessageLength)
            throw new ArgumentException("History message must be at most 1000 characters.", nameof(entry));
        if (!Enum.IsDefined(entry.Status))
            throw new ArgumentOutOfRangeException(nameof(entry), "Unknown operation status.");
        if (entry.FinishedAt < entry.StartedAt)
            throw new ArgumentException("Finish time cannot precede start time.", nameof(entry));
    }
}
