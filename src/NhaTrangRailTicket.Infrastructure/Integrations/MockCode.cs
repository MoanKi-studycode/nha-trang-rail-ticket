using System.Security.Cryptography;

namespace NhaTrangRailTicket.Infrastructure.Integrations;

internal static class MockCode
{
    private const string Characters = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    private const int Length = 6;

    public static string Create() => RandomNumberGenerator.GetString(Characters, Length);
}
