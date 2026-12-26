namespace NhaTrangRailTicket.Application.DTOs;

public sealed record LoginResult(LoginStatus Status, AuthenticatedEmployee? Employee = null, DateTime? LockedUntilUtc = null);
