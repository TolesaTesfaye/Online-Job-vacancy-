# Build stage
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /app

# Copy solution file and global.json first
COPY OnlineJobVacancy.sln global.json ./

# Copy all project files
COPY src/ src/
COPY tests/ tests/

# Restore dependencies
RUN dotnet restore OnlineJobVacancy.sln

# Build
RUN dotnet build OnlineJobVacancy.sln -c Release --no-restore

# Publish
RUN dotnet publish src/OnlineJobVacancy.API/OnlineJobVacancy.API.csproj -c Release -o /app/publish --no-build

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:11.0
WORKDIR /app

# Install curl for healthchecks
RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

COPY --from=build /app/publish .
RUN mkdir -p /app/uploads/resumes

EXPOSE 5050

ENV ASPNETCORE_URLS=http://+:5050
ENV ASPNETCORE_ENVIRONMENT=Production

# Health check
HEALTHCHECK --interval=30s --timeout=10s --start-period=40s --retries=3 \
    CMD curl -f http://localhost:5050/health || exit 1

ENTRYPOINT ["dotnet", "OnlineJobVacancy.API.dll"]
