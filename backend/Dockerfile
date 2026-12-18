# Steg 1: bygg API:t med .NET SDK
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /app
COPY src/Servicelogg.Api/Servicelogg.Api.csproj src/Servicelogg.Api/
RUN dotnet restore src/Servicelogg.Api/Servicelogg.Api.csproj
COPY src/ src/
RUN dotnet publish src/Servicelogg.Api/Servicelogg.Api.csproj -c Release -o /out --no-restore

# Steg 2: kör API:t i en mindre image utan SDK
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /out .
ENV ASPNETCORE_ENVIRONMENT=Production
# Render anger porten i variabeln PORT
CMD ["sh", "-c", "ASPNETCORE_HTTP_PORTS=${PORT:-8080} exec dotnet Servicelogg.Api.dll"]
