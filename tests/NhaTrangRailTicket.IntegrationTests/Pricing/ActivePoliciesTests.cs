using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NhaTrangRailTicket.Application.Services;
using NhaTrangRailTicket.Domain.Enums;
using NhaTrangRailTicket.IntegrationTests.Persistence;
using NhaTrangRailTicket.IntegrationTests.Seats;

namespace NhaTrangRailTicket.IntegrationTests.Pricing;

public class ActivePoliciesTests
{
    [SqlServerFact]
    public async Task Only_active_policies_are_offered_and_only_to_sellers()
    {
        await using var seller = await SeatTestContext.CreateAsync();
        await using (var context = seller.CreateDbContext())
        {
            var studentPolicy = await context.ChinhSachUuDai.SingleAsync(policy => policy.MaChinhSach == "CS-SINHVIEN");
            studentPolicy.TrangThaiApDung = "Ngừng áp dụng";
            await context.SaveChangesAsync();
        }

        await using var scope = seller.Services.CreateAsyncScope();
        var policies = await scope.ServiceProvider.GetRequiredService<PricingService>().GetActivePoliciesAsync();
        Assert.Equal(["CS-TOANVE", "CS-CAOTUOI", "CS-TREEM"], policies.Select(policy => policy.MaChinhSach));

        await using var accountant = await SeatTestContext.CreateAsync(VaiTro.KeToan);
        await using var accountantScope = accountant.Services.CreateAsyncScope();
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            accountantScope.ServiceProvider.GetRequiredService<PricingService>().GetActivePoliciesAsync());
    }
}
