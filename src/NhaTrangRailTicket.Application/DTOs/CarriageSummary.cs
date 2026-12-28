using NhaTrangRailTicket.Domain.Rules;

namespace NhaTrangRailTicket.Application.DTOs;

public sealed record CarriageSummary(string MaToa, int SoToa, string LoaiToa, int SoLuongCho, int SoChoTrong)
{
    public bool CoBanCho => QuyTacToaXe.CoBanCho(LoaiToa);

    public string TenLoai => QuyTacToaXe.TenLoai(LoaiToa);

    public string? KyHieu => QuyTacToaXe.KyHieu(LoaiToa, SoLuongCho);

    public string MoTa => QuyTacToaXe.MoTa(LoaiToa, SoLuongCho);
}
