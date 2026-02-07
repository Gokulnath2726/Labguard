FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["LabGuard.Shared/LabGuard.Shared.csproj", "LabGuard.Shared/"]
COPY ["LabGuard.Host/LabGuard.Host.csproj", "LabGuard.Host/"]

RUN dotnet restore "LabGuard.Host/LabGuard.Host.csproj"
RUN dotnet restore "LabGuard.Shared/LabGuard.Shared.csproj"

COPY . .
WORKDIR "/src/LabGuard.Host"
RUN dotnet build "LabGuard.Host.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "LabGuard.Host.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=publish /app/publish .

EXPOSE 5000 5001
ENTRYPOINT ["dotnet", "LabGuard.Host.dll"]
