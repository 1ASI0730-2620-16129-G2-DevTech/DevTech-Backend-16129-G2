# Build stage: restores the packages and publishes the API in Release mode
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /source

COPY DevTech/DevTech.csproj DevTech/
RUN dotnet restore DevTech/DevTech.csproj

COPY . .
RUN dotnet publish DevTech/DevTech.csproj -c Release -o /app --no-restore

# Runtime stage: only the ASP.NET Core runtime and the published files
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app .

ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "DevTech.dll"]
