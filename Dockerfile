# syntax=docker/dockerfile:1

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Restore from project files first so Docker can reuse the package-cache layer.
COPY ["VejleProcurement.sln", "./"]
COPY ["src/VejleProcurement.Application/VejleProcurement.Application.csproj", "src/VejleProcurement.Application/"]
COPY ["src/VejleProcurement.Domain/VejleProcurement.Domain.csproj", "src/VejleProcurement.Domain/"]
COPY ["src/VejleProcurement.Infrastructure/VejleProcurement.Infrastructure.csproj", "src/VejleProcurement.Infrastructure/"]
COPY ["src/VejleProcurement.Web/VejleProcurement.Web.csproj", "src/VejleProcurement.Web/"]
COPY ["tests/VejleProcurement.DomainTests/VejleProcurement.DomainTests.csproj", "tests/VejleProcurement.DomainTests/"]
COPY ["tests/VejleProcurement.IntegrationTests/VejleProcurement.IntegrationTests.csproj", "tests/VejleProcurement.IntegrationTests/"]
RUN dotnet restore VejleProcurement.sln

COPY . .
RUN dotnet build VejleProcurement.sln --no-restore --configuration Release

# Publish depends on this stage. Consequently every image build runs the full test suite.
FROM build AS tested
RUN dotnet test VejleProcurement.sln --no-build --no-restore --configuration Release --verbosity minimal -m:1

# A solution-level Release build can leave the Blazor framework static-web-asset
# manifest incomplete. Refresh the web project's restore metadata after the
# tested solution build so both Docker runtime targets include that framework asset.
FROM tested AS web-restored
RUN dotnet restore src/VejleProcurement.Web/VejleProcurement.Web.csproj --force

FROM web-restored AS web-release
RUN dotnet clean src/VejleProcurement.Web/VejleProcurement.Web.csproj --configuration Release \
    && dotnet build src/VejleProcurement.Web/VejleProcurement.Web.csproj \
        --no-restore \
        --configuration Release

FROM web-restored AS publish
RUN dotnet clean src/VejleProcurement.Web/VejleProcurement.Web.csproj --configuration Release \
    && dotnet publish src/VejleProcurement.Web/VejleProcurement.Web.csproj \
        --no-restore \
        --configuration Release \
        --output /app/publish

# This image is deliberately used by docker compose during local development.
# Its startup command runs the tests again before starting the web application.
FROM web-release AS development
COPY scripts/container-start.sh /usr/local/bin/container-start
RUN chmod +x /usr/local/bin/container-start
ENV ASPNETCORE_ENVIRONMENT=Development
ENV ASPNETCORE_URLS=https://+:8080
EXPOSE 8080
ENTRYPOINT ["/usr/local/bin/container-start"]

# The final image only contains the published web application. Tests have already passed
# in the tested stage above; a runtime container should not require the SDK or test source.
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
COPY --from=publish /app/publish .
RUN chown -R $APP_UID:$APP_UID /app
USER $APP_UID
ENTRYPOINT ["dotnet", "VejleProcurement.Web.dll"]
