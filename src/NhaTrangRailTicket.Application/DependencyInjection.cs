using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NhaTrangRailTicket.Application.DTOs;
using NhaTrangRailTicket.Application.Services;
using NhaTrangRailTicket.Application.Validators;

namespace NhaTrangRailTicket.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        services.AddSingleton<SeatStateNotifier>();
        services.AddSingleton<IValidator<PassengerInput>, PassengerInputValidator>();
        services.AddSingleton<IValidator<ExchangeReturnRequest>, ExchangeReturnRequestValidator>();
        services.AddSingleton<IValidator<OpenShiftRequest>, OpenShiftRequestValidator>();
        services.AddScoped<AuthService>();
        services.AddScoped<TrainScheduleService>();
        services.AddScoped<SeatReservationService>();
        services.AddScoped<ExpiredSeatReleaseService>();
        services.AddScoped<PassengerService>();
        services.AddScoped<PricingService>();
        services.AddScoped<TicketIssuingService>();
        services.AddScoped<HeldTicketService>();
        services.AddScoped<PaymentService>();
        services.AddScoped<BoardingPassService>();
        services.AddScoped<TicketPaymentRecorder>();
        services.AddScoped<TicketExchangeReturnService>();
        services.AddScoped<ExchangeReturnApprovalService>();
        services.AddScoped<ExchangeReturnQueryService>();
        services.AddScoped<TicketLookupService>();
        services.AddScoped<DamagedTicketService>();
        services.AddScoped<AuditLogQueryService>();
        services.AddScoped<ShiftService>();
        services.AddScoped<ShiftTicketService>();

        return services;
    }
}
