namespace NhaTrangRailTicket.Web.Components.Trips;

public sealed record ReservedSeat(
    string MaCho,
    int SoCho,
    string CarriageLabel,
    string TripLabel,
    decimal DonGiaGoc,
    DateTime GiuTamHetHan,
    byte[] RowVersion);
