using FluentValidation;
using Microsoft.AspNetCore.Components;
using NhaTrangRailTicket.Application.Services;

namespace NhaTrangRailTicket.Web.Components.Shared;

public abstract class ServerActionComponent : ComponentBase
{
    protected bool IsBusy { get; private set; }

    protected string? ErrorMessage { get; set; }

    protected async Task RunAsync(Func<Task> action)
    {
        if (IsBusy)
        {
            return;
        }

        IsBusy = true;
        ErrorMessage = null;
        try
        {
            await action();
        }
        catch (BusinessRuleException exception)
        {
            ErrorMessage = exception.Message;
        }
        catch (ValidationException exception)
        {
            ErrorMessage = string.Join(" ", exception.Errors.Select(error => error.ErrorMessage).Distinct());
        }
        catch (UnauthorizedAccessException)
        {
            ErrorMessage = "Tài khoản của bạn không được làm thao tác này.";
        }
        finally
        {
            IsBusy = false;
        }
    }
}
