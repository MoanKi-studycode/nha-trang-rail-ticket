using NhaTrangRailTicket.Domain.Enums;

namespace NhaTrangRailTicket.Web.Navigation;

public sealed record MenuItem(string Path, string Label, string Description, params VaiTro[] AllowedRoles);
