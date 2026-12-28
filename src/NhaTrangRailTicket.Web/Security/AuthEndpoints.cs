using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using NhaTrangRailTicket.Application.DTOs;
using NhaTrangRailTicket.Application.Services;

namespace NhaTrangRailTicket.Web.Security;

public static class AuthEndpoints
{
    public const string LoginPagePath = "/login";
    public const string LoginPath = "/auth/login";
    public const string LogoutPath = "/auth/logout";
    public const string ReturnUrlParameter = "returnUrl";
    public const string ErrorParameter = "error";
    public const string ExpiredFormError = "ExpiredForm";
    public const string ExpiredFormUrl = $"{LoginPagePath}?{ErrorParameter}={ExpiredFormError}";
    private const string HomePath = "/";

    public static void MapAuthEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost(LoginPath, LoginAsync);
        endpoints.MapPost(LogoutPath, LogoutAsync);
    }

    private static async Task<RedirectHttpResult> LoginAsync(
        [FromForm] string? userName,
        [FromForm] string? password,
        [FromForm] string? returnUrl,
        AuthService authService,
        HttpContext httpContext,
        CancellationToken cancellationToken)
    {
        var localReturnUrl = RedirectHttpResult.IsLocalUrl(returnUrl) ? returnUrl! : HomePath;
        var result = await authService.LoginAsync(userName?.Trim() ?? string.Empty, password ?? string.Empty, cancellationToken);
        if (result.Employee is null)
        {
            return TypedResults.LocalRedirect(BuildLoginPageUrl(result.Status, localReturnUrl));
        }

        await httpContext.SignInAsync(EmployeePrincipal.Create(result.Employee));
        return TypedResults.LocalRedirect(localReturnUrl);
    }

    private static async Task<RedirectHttpResult> LogoutAsync(IFormCollection form, HttpContext httpContext)
    {
        await httpContext.SignOutAsync();
        return TypedResults.LocalRedirect(LoginPagePath);
    }

    private static string BuildLoginPageUrl(LoginStatus status, string returnUrl) =>
        LoginPagePath + QueryString.Create(new Dictionary<string, string?>
        {
            [ErrorParameter] = status.ToString(),
            [ReturnUrlParameter] = returnUrl
        });
}
