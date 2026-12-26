using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using NhaTrangRailTicket.Application.Abstractions;

namespace NhaTrangRailTicket.Infrastructure.Persistence;

internal sealed class ActiveSeatConflictDetector : IActiveSeatConflictDetector
{
    private const int DuplicateKeyInUniqueIndex = 2601;
    private const int DuplicateKeyInUniqueConstraint = 2627;

    public bool IsActiveSeatConflict(DbUpdateException exception) =>
        exception.InnerException is SqlException { Number: DuplicateKeyInUniqueIndex or DuplicateKeyInUniqueConstraint } sqlException
        && sqlException.Message.Contains(DatabaseIndexNames.ActiveSeat, StringComparison.Ordinal);
}
