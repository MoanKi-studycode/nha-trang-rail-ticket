namespace NhaTrangRailTicket.Application.Abstractions;

public interface IAppDbContextFactory
{
    Task<IAppDbContext> CreateAsync(CancellationToken cancellationToken = default);
}
