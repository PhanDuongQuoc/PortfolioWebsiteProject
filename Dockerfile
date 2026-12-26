FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY PortfolioWebsiteProject/PortfolioWebsiteProject/PortfolioWebsiteProject.csproj PortfolioWebsiteProject/PortfolioWebsiteProject/
RUN dotnet restore PortfolioWebsiteProject/PortfolioWebsiteProject/PortfolioWebsiteProject.csproj

COPY PortfolioWebsiteProject/PortfolioWebsiteProject/ PortfolioWebsiteProject/PortfolioWebsiteProject/
WORKDIR /src/PortfolioWebsiteProject/PortfolioWebsiteProject
RUN dotnet publish PortfolioWebsiteProject.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 8080
ENTRYPOINT ["sh", "-c", "dotnet PortfolioWebsiteProject.dll --urls http://0.0.0.0:${PORT:-8080}"]
