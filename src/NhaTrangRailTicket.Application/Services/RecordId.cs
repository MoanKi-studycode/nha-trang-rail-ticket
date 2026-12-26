using System.Security.Cryptography;

namespace NhaTrangRailTicket.Application.Services;

internal static class RecordId
{
    private const string Characters = "23456789ABCDEFGHJKLMNPQRSTUVWXYZ";
    private const int RandomLength = 16;

    public static string Create(string prefix) =>
        $"{prefix}-{RandomNumberGenerator.GetString(Characters, RandomLength)}";
}
