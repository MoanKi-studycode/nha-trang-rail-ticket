using FluentValidation;
using NhaTrangRailTicket.Application.DTOs;
using NhaTrangRailTicket.Domain.Rules;

namespace NhaTrangRailTicket.Application.Validators;

public class ExchangeReturnRequestValidator : AbstractValidator<ExchangeReturnRequest>
{
    public ExchangeReturnRequestValidator()
    {
        RuleFor(request => request.TyLeKhauTru)
            .Must(QuyTacBienBan.TyLeHopLe).WithMessage("Tỷ lệ khấu trừ phải từ 0 đến 100.")
            .PrecisionScale(5, 2, ignoreTrailingZeros: true).WithMessage("Tỷ lệ khấu trừ có tối đa 2 chữ số thập phân.");

        RuleFor(request => request.LyDo)
            .MaximumLength(200).WithMessage("Lý do tối đa 200 ký tự.");
    }
}
