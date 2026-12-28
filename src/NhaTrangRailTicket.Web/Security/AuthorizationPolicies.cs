namespace NhaTrangRailTicket.Web.Security;

public static class AuthorizationPolicies
{
    public const string RequireSeller = nameof(RequireSeller);
    public const string RequireAccountant = nameof(RequireAccountant);
    public const string RequireSellerOrAccountant = nameof(RequireSellerOrAccountant);
    public const string RequireSellerOrSupervisor = nameof(RequireSellerOrSupervisor);
    public const string RequireSupervisor = nameof(RequireSupervisor);
}
