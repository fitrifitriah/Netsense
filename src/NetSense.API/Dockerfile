FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["src/NetSense.API/NetSense.API.csproj", "src/NetSense.API/"]
COPY ["src/NetSense.Core/NetSense.Core.csproj", "src/NetSense.Core/"]
COPY ["src/NetSense.Shared/NetSense.Shared.csproj", "src/NetSense.Shared/"]
COPY ["src/NetSense.Infrastructure/NetSense.Infrastructure.csproj", "src/NetSense.Infrastructure/"]
RUN dotnet restore "src/NetSense.API/NetSense.API.csproj"

COPY . .
WORKDIR "/src/src/NetSense.API"
RUN dotnet build "NetSense.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "NetSense.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "NetSense.API.dll"]
