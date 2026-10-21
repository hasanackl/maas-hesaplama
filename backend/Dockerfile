# Build stage: restore and publish the API with the .NET SDK image
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish src/MaasHesaplama.API/MaasHesaplama.API.csproj -c Release -o /app

# Run stage: only the small ASP.NET runtime image
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app .

# Render sends traffic to port 10000 by default
ENV ASPNETCORE_HTTP_PORTS=10000
EXPOSE 10000

ENTRYPOINT ["dotnet", "MaasHesaplama.API.dll"]
