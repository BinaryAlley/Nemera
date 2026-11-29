# This stage is used when running from VS in fast mode (Default for Debug configuration).
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
# Curl is used by the container healthcheck to probe the /health endpoints.
# FFmpeg is used by the API server to remux or transcode audio the browser cannot play directly.
# The package comes from the base image distribution and is not version-pinned, so the encoder set can change with a base image rebuild.
# The API startup probe verifies the encoders the normalization catalog uses and reports a missing one at startup. Pin the base image digest
# or the package version when a fully reproducible toolchain is required.
RUN apt-get update \
    && apt-get install -y --no-install-recommends curl ffmpeg \
    && rm -rf /var/lib/apt/lists/* \
    && mkdir -p /app /logs && chown -R app:app /app /logs
USER app
WORKDIR /app
EXPOSE 5214

# ==== Stage 1: Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0.100 AS build

ARG BUILD_CONFIGURATION=Release

WORKDIR /src

# Restore NuGet packages (keeping this section separate from the rest of the project files allows Docker to cache the restored packages).
COPY ["Directory.Build.props", "."]
COPY ["Directory.Packages.props", "."]
COPY ["global.json", "."]
COPY ["src/AssemblyInfo_Shared.cs", "src/"]
COPY ["src/Directory.Build.props", "src/"]
COPY ["src/Nemera.Presentation.Api/Nemera.Presentation.Api.csproj", "src/Nemera.Presentation.Api/"]
COPY ["src/Nemera.Application/Nemera.Application.csproj", "src/Nemera.Application/"]
COPY ["src/Nemera.Contracts/Nemera.Contracts.csproj", "src/Nemera.Contracts/"]
COPY ["src/Nemera.Domain/Nemera.Domain.csproj", "src/Nemera.Domain/"]
COPY ["src/Nemera.Domain.SharedKernel/Nemera.Domain.SharedKernel.csproj", "src/Nemera.Domain.SharedKernel/"]
COPY ["src/Nemera.Infrastructure/Nemera.Infrastructure.csproj", "src/Nemera.Infrastructure/"]
COPY ["src/Nemera.DataAccess/Nemera.DataAccess.csproj", "src/Nemera.DataAccess/"]
COPY ["src/Nemera.Plugins.Contracts/Nemera.Plugins.Contracts.csproj", "src/Nemera.Plugins.Contracts/"]

RUN dotnet restore "./src/Nemera.Presentation.Api/Nemera.Presentation.Api.csproj" /p:BaseOutputPath=/app/publish/

# Build the project.
COPY ["src/", "src/"]
COPY ["build/", "build/"]
WORKDIR /src/src/Nemera.Presentation.Api

RUN dotnet build "./Nemera.Presentation.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build /p:BaseOutputPath=/app/publish/

# ==== Stage 2: Publish stage
FROM build AS publish

ARG BUILD_CONFIGURATION=Release

RUN dotnet publish "./Nemera.Presentation.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false /p:BaseOutputPath=/app/publish/ -p:BundledPluginsPredeployed=true
# Build the bundled plugins into the publish folder, so the image contains the same plugin binaries as the verified release artifact.
COPY ["plugins/", "/src/plugins/"]
RUN dotnet msbuild "/src/build/build.proj" -t:BuildBundledPlugins -p:Configuration=$BUILD_CONFIGURATION -p:NemeraPluginsOutputDirectory=/app/publish/plugins/

# ==== Stage 3: Run stage
#FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
FROM base AS final

WORKDIR /app

# The app user must own the published files, because the plugin installer writes into /app/plugins.
COPY --from=publish --chown=app:app /app/publish .
# The HTTP port is controlled per run mode: launchSettings.json for local development, ASPNETCORE_HTTP_PORTS here for
# Docker, and for a published DLL run directly on a host, ASPNETCORE_URLS (or ASPNETCORE_HTTP_PORTS) must be set.
ENV ASPNETCORE_HTTP_PORTS=5214
EXPOSE 5214
ENTRYPOINT ["dotnet", "Nemera.Presentation.Api.dll"]

# To build this Docker image, run the following command from the root of the project (location of the .slnx solution file):
# docker build --no-cache -t nemera-api -f src/Nemera.Presentation.Api/Dockerfile .
