# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy csproj files and restore dependencies
COPY ["src/DotnetTemplate.API/DotnetTemplate.API.csproj", "src/DotnetTemplate.API/"]
COPY ["src/DotnetTemplate.Application/DotnetTemplate.Application.csproj", "src/DotnetTemplate.Application/"]
COPY ["src/DotnetTemplate.Domain/DotnetTemplate.Domain.csproj", "src/DotnetTemplate.Domain/"]
COPY ["src/DotnetTemplate.Infrastructure/DotnetTemplate.Infrastructure.csproj", "src/DotnetTemplate.Infrastructure/"]

RUN dotnet restore "src/DotnetTemplate.API/DotnetTemplate.API.csproj"

# Copy all source files
COPY . .

# Build the application
WORKDIR "/src/src/DotnetTemplate.API"
RUN dotnet build "DotnetTemplate.API.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "DotnetTemplate.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

# Install curl for healthcheck
RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

# Copy published files
COPY --from=publish /app/publish .

# Create logs directory
RUN mkdir -p /app/logs

# Set environment variables
ENV ASPNETCORE_URLS=http://+:5000
ENV ASPNETCORE_ENVIRONMENT=Production

# Expose port
EXPOSE 5000

# Health check
HEALTHCHECK --interval=30s --timeout=3s --start-period=5s --retries=3 \
  CMD curl -f http://localhost:5000/health || exit 1

# Run the application
ENTRYPOINT ["dotnet", "DotnetTemplate.API.dll"]

# Made with Bob
