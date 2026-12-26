using System.Globalization;
using FluentValidation;
using NhaTrangRailTicket.Application.DTOs;
using NhaTrangRailTicket.Application.Services;
using NhaTrangRailTicket.Domain.Rules;

namespace NhaTrangRailTicket.Application.Validators;

public class PassengerInputValidator : AbstractValidator<PassengerInput>
{
    private const string BirthDateFormat = "dd/MM/yyyy";
    private static readonly DateOnly EarliestBirthDate = new(1900, 1, 1);

    public PassengerInputValidator(TimeProvider timeProvider)
    {
        RuleFor(input => input.HoTen)
            .NotEmpty().WithMessage("Phải nhập họ tên hành khách.")
            .MaximumLength(100).WithMessage("Họ tên tối đa 100 ký tự.");

        RuleFor(input => input.LoaiGiayTo)
            .Must(QuyTacHanhKhach.LoaiGiayToHopLe).WithMessage("Loại giấy tờ phải là CCCD, Hộ chiếu hoặc Ngày sinh.");

        RuleFor(input => input.SoDienThoai)
            .Matches(@"^\+?[0-9]{9,14}\z").WithMessage("Số điện thoại không hợp lệ.");

        RuleFor(input => input.SoGiayTo_NgaySinh)
            .Matches(@"^[0-9]{12}\z").WithMessage("Số CCCD phải gồm đúng 12 chữ số.")
            .When(input => input.LoaiGiayTo == QuyTacHanhKhach.GiayToCccd);

        RuleFor(input => input.SoGiayTo_NgaySinh)
            .Matches(@"^[A-Z0-9]{6,9}\z").WithMessage("Số hộ chiếu gồm 6 đến 9 chữ cái hoặc chữ số.")
            .When(input => input.LoaiGiayTo == QuyTacHanhKhach.GiayToHoChieu);

        RuleFor(input => input.SoGiayTo_NgaySinh)
            .Must(text => IsPastDate(text, timeProvider.GetVietnamToday()))
            .WithMessage($"Ngày sinh phải theo dạng {BirthDateFormat} và không ở tương lai.")
            .When(input => input.LoaiGiayTo == QuyTacHanhKhach.GiayToNgaySinh);
    }

    private static bool IsPastDate(string text, DateOnly today) =>
        DateOnly.TryParseExact(text, BirthDateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var birthDate)
        && birthDate >= EarliestBirthDate
        && birthDate <= today;
}
