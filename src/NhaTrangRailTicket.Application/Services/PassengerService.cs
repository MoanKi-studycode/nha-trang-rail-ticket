using FluentValidation;
using NhaTrangRailTicket.Application.DTOs;
using NhaTrangRailTicket.Domain.Entities;

namespace NhaTrangRailTicket.Application.Services;

public class PassengerService(IValidator<PassengerInput> validator)
{
    public HanhKhach CreatePassenger(PassengerInput input)
    {
        var normalized = Normalize(input);
        validator.ValidateAndThrow(normalized);

        return new HanhKhach
        {
            MaHanhKhach = RecordId.Create("HK"),
            HoTen = normalized.HoTen,
            LoaiGiayTo = normalized.LoaiGiayTo,
            SoGiayTo_NgaySinh = normalized.SoGiayTo_NgaySinh,
            SoDienThoai = normalized.SoDienThoai
        };
    }

    private static PassengerInput Normalize(PassengerInput input) => new(
        input.HoTen.Trim(),
        input.LoaiGiayTo.Trim(),
        input.SoGiayTo_NgaySinh.Trim().ToUpperInvariant(),
        string.IsNullOrWhiteSpace(input.SoDienThoai) ? null : input.SoDienThoai.Trim());
}
