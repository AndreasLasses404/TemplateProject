FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

# Npgsql probes for GSSAPI support on startup; the slim base image omits it,
# which otherwise logs a spurious "cannot open shared object file" error.
RUN apt-get update \
    && apt-get install -y --no-install-recommends libgssapi-krb5-2 \
    && rm -rf /var/lib/apt/lists/*

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY ["src/TemplateProject.Api/TemplateProject.Api.csproj", "src/TemplateProject.Api/"]
COPY ["src/TemplateProject.Application/TemplateProject.Application.csproj", "src/TemplateProject.Application/"]
COPY ["src/TemplateProject.Infrastructure/TemplateProject.Infrastructure.csproj", "src/TemplateProject.Infrastructure/"]
COPY ["src/TemplateProject.Domain/TemplateProject.Domain.csproj", "src/TemplateProject.Domain/"]
COPY ["src/TemplateProject.Contracts/TemplateProject.Contracts.csproj", "src/TemplateProject.Contracts/"]
RUN dotnet restore "src/TemplateProject.Api/TemplateProject.Api.csproj"

COPY src/ src/
WORKDIR "/src/src/TemplateProject.Api"
RUN dotnet build "TemplateProject.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build --no-restore

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "TemplateProject.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish --no-restore /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "TemplateProject.Api.dll"]
