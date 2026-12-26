using Microsoft.EntityFrameworkCore;

namespace NhaTrangRailTicket.Application.Abstractions;

public interface IActiveSeatConflictDetector
{
    bool IsActiveSeatConflict(DbUpdateException exception);
}
