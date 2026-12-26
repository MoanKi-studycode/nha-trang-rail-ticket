using Microsoft.EntityFrameworkCore;
using NhaTrangRailTicket.Application.Abstractions;

namespace NhaTrangRailTicket.Infrastructure.Persistence;

internal sealed class AppDbContextFactory(IDbContextFactory<AppDbContext> contextFactory) : IAppDbContextFactory
{
    public async Task<IAppDbContext> CreateAsync(CancellationToken cancellationToken = default) =>
        await contextFactory.CreateDbContextAsync(cancellationToken);
}
