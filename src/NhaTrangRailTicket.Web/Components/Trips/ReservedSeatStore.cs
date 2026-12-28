using System.Security.Cryptography;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using NhaTrangRailTicket.Application.Abstractions;

namespace NhaTrangRailTicket.Web.Components.Trips;

public sealed class ReservedSeatStore(
    ProtectedSessionStorage storage,
    ICurrentEmployeeAccessor currentEmployee,
    TimeProvider timeProvider)
{
    public async Task<List<ReservedSeat>> LoadAsync()
    {
        var key = await GetKeyAsync();
        try
        {
            var stored = await storage.GetAsync<List<ReservedSeat>>(key);
            var now = timeProvider.GetUtcNow().UtcDateTime;

            return stored.Value?.Where(seat => seat.GiuTamHetHan > now).ToList() ?? [];
        }
        catch (CryptographicException)
        {
            await storage.DeleteAsync(key);
            return [];
        }
    }

    public async Task SaveAsync(List<ReservedSeat> seats) => await storage.SetAsync(await GetKeyAsync(), seats);

    private async Task<string> GetKeyAsync() => $"cho-dang-giu-{(await currentEmployee.GetAsync())?.MaNhanVien}";
}
