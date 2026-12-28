using NhaTrangRailTicket.Application;
using NhaTrangRailTicket.Infrastructure;
using NhaTrangRailTicket.Web;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddRailTicketWeb();

var app = builder.Build();

if (app.Environment.IsDevelopment() || app.Environment.IsEnvironment("Demo"))
{
    await app.Services.MigrateDatabaseAsync();
    await app.Services.SeedDemoDataAsync();
}

app.UseRailTicketWeb();

await app.RunAsync();
