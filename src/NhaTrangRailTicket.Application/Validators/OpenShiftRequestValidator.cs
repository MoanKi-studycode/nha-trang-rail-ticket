using FluentValidation;
using NhaTrangRailTicket.Application.DTOs;

namespace NhaTrangRailTicket.Application.Validators;

public class OpenShiftRequestValidator : AbstractValidator<OpenShiftRequest>
{
    public OpenShiftRequestValidator() =>
        RuleFor(request => request.TenCa)
            .NotEmpty().WithMessage("Phải nhập tên ca.")
            .MaximumLength(30).WithMessage("Tên ca tối đa 30 ký tự.");
}
