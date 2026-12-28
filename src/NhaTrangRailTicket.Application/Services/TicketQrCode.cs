namespace NhaTrangRailTicket.Application.Services;

internal static class TicketQrCode
{
    public static string Create(string ticketId, string tripId, string seatId) => $"NTRT|{ticketId}|{tripId}|{seatId}";
}
