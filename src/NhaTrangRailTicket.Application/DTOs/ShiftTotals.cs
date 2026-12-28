namespace NhaTrangRailTicket.Application.DTOs;

public sealed record ShiftTotals(decimal TienMat, decimal ChuyenKhoan, decimal Pos, decimal TienHoan, int SoLuongVeHong)
{
    public decimal TongThu => TienMat + ChuyenKhoan + Pos;

    public decimal TienMatBanGiao => TienMat - TienHoan;
}
