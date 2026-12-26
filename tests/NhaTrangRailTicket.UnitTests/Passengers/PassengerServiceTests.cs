using FluentValidation;
using NhaTrangRailTicket.Application.DTOs;
using NhaTrangRailTicket.Application.Services;
using NhaTrangRailTicket.Application.Validators;
using NhaTrangRailTicket.Domain.Rules;

namespace NhaTrangRailTicket.UnitTests.Passengers;

public class PassengerServiceTests
{
    private static readonly DateTimeOffset LateEveningUtc = new(2026, 1, 1, 18, 0, 0, TimeSpan.Zero);
    private readonly PassengerService _service = new(new PassengerInputValidator(new FixedTimeProvider(LateEveningUtc)));

    [Theory]
    [InlineData("CCCD", "000000000000")]
    [InlineData("Hộ chiếu", "X0000000")]
    [InlineData("Hộ chiếu", "ABC123")]
    [InlineData("Ngày sinh", "29/02/2020")]
    [InlineData("Ngày sinh", "02/01/2026")]
    public void Valid_identity_is_accepted(string documentType, string documentValue)
    {
        var passenger = _service.CreatePassenger(new PassengerInput("Khách Mẫu", documentType, documentValue));

        Assert.True(QuyTacHanhKhach.DaDinhDanh(passenger));
        Assert.Equal(documentValue, passenger.SoGiayTo_NgaySinh);
    }

    [Theory]
    [InlineData("CCCD", "00000000000")]
    [InlineData("CCCD", "0000000000000")]
    [InlineData("CCCD", "00000000000A")]
    [InlineData("CCCD", "٠٠٠٠٠٠٠٠٠٠٠٠")]
    [InlineData("Hộ chiếu", "X0000")]
    [InlineData("Hộ chiếu", "X000000000")]
    [InlineData("Hộ chiếu", "X000 000")]
    [InlineData("Ngày sinh", "29/02/2021")]
    [InlineData("Ngày sinh", "2020-02-29")]
    [InlineData("Ngày sinh", "03/01/2026")]
    [InlineData("Ngày sinh", "31/12/1899")]
    [InlineData("Ngày sinh", "")]
    [InlineData("CCCD", "")]
    [InlineData("Bằng lái xe", "000000000000")]
    [InlineData("", "000000000000")]
    public void Invalid_identity_is_rejected(string documentType, string documentValue) =>
        Assert.Throws<ValidationException>(() =>
            _service.CreatePassenger(new PassengerInput("Khách Mẫu", documentType, documentValue)));

    [Theory]
    [InlineData("", null)]
    [InlineData("   ", null)]
    [InlineData("Khách Mẫu", "0000")]
    [InlineData("Khách Mẫu", "so-dien-thoai")]
    public void Invalid_name_or_phone_is_rejected(string fullName, string? phone) =>
        Assert.Throws<ValidationException>(() =>
            _service.CreatePassenger(new PassengerInput(fullName, "CCCD", "000000000000", phone)));

    [Fact]
    public void Input_is_trimmed_and_ids_fit_the_column()
    {
        var first = _service.CreatePassenger(new PassengerInput(" Khách Mẫu ", "Hộ chiếu", " x0000000 ", "  "));
        var second = _service.CreatePassenger(new PassengerInput("Khách Mẫu", "Hộ chiếu", "X0000000", "0000000000"));

        Assert.Equal("Khách Mẫu", first.HoTen);
        Assert.Equal("X0000000", first.SoGiayTo_NgaySinh);
        Assert.Null(first.SoDienThoai);
        Assert.Equal("0000000000", second.SoDienThoai);
        Assert.NotEqual(first.MaHanhKhach, second.MaHanhKhach);
        Assert.InRange(first.MaHanhKhach.Length, 1, 20);
    }

    private sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}
