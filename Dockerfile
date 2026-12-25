FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /source
COPY src/NhaTrangRailTicket.Domain/*.csproj src/NhaTrangRailTicket.Domain/
COPY src/NhaTrangRailTicket.Application/*.csproj src/NhaTrangRailTicket.Application/
COPY src/NhaTrangRailTicket.Infrastructure/*.csproj src/NhaTrangRailTicket.Infrastructure/
COPY src/NhaTrangRailTicket.Web/*.csproj src/NhaTrangRailTicket.Web/
RUN dotnet restore src/NhaTrangRailTicket.Web/NhaTrangRailTicket.Web.csproj
COPY src/ src/
RUN dotnet publish src/NhaTrangRailTicket.Web/NhaTrangRailTicket.Web.csproj --no-restore -c Release -o /publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /publish .
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "NhaTrangRailTicket.Web.dll"]
