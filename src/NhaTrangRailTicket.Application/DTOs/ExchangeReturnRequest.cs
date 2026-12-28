using NhaTrangRailTicket.Domain.Enums;

namespace NhaTrangRailTicket.Application.DTOs;

public sealed record ExchangeReturnRequest(string MaVe, decimal TyLeKhauTru, string? LyDo = null, string? MaVeMoi = null)
{
    public LoaiYeuCau LoaiYeuCau => MaVeMoi is null ? LoaiYeuCau.TraVe : LoaiYeuCau.DoiVe;
}
