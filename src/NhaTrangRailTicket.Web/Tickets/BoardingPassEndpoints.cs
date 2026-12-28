using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using NhaTrangRailTicket.Application.Services;
using NhaTrangRailTicket.Web.Security;

namespace NhaTrangRailTicket.Web.Tickets;

public static class BoardingPassEndpoints
{
    private const string Path = "/boarding-passes";
    private const string TicketParameter = "ve";

    public static void MapBoardingPassEndpoints(this IEndpointRouteBuilder endpoints) =>
        endpoints.MapGet(Path, DownloadAsync).RequireAuthorization(AuthorizationPolicies.RequireSeller);

    public static string BuildUrl(IEnumerable<string> ticketIds) =>
        Path + QueryString.Create(ticketIds.Select(ticketId => KeyValuePair.Create(TicketParameter, (string?)ticketId)));

    private static async Task<Results<FileContentHttpResult, NotFound>> DownloadAsync(
        [FromQuery(Name = TicketParameter)] string[] ticketIds,
        HttpContext httpContext,
        AuthenticationStateProvider authenticationStateProvider,
        BoardingPassService boardingPasses,
        CancellationToken cancellationToken)
    {
        if (ticketIds.Length == 0)
        {
            return TypedResults.NotFound();
        }

        ((IHostEnvironmentAuthenticationStateProvider)authenticationStateProvider)
            .SetAuthenticationState(Task.FromResult(new AuthenticationState(httpContext.User)));
        try
        {
            var pdf = await boardingPasses.CreatePdfAsync(ticketIds, cancellationToken);
            return TypedResults.File(pdf, "application/pdf", $"the-len-tau-{ticketIds[0]}.pdf");
        }
        catch (BusinessRuleException)
        {
            return TypedResults.NotFound();
        }
    }
}
