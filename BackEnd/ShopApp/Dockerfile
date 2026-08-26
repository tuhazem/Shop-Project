# ==========================================
# 1. Base Runtime Image (.NET 9 ASP.NET Core)
# ==========================================
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# Configure ASP.NET Core environment for containerized execution
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_HTTP_PORTS=8080
ENV DOTNET_RUNNING_IN_CONTAINER=true

# Security: Run as non-root user (built into .NET 8/9 images)
USER $APP_UID

# ==========================================
# 2. SDK Build Image (Layer Caching Enabled)
# ==========================================
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Step A: Copy csproj files separately to maximize Docker layer caching
COPY ["ShopProject.sln", "./"]
COPY ["ShopProject.Domain/ShopProject.Domain.csproj", "ShopProject.Domain/"]
COPY ["ShopProject.Application/ShopProject.Application.csproj", "ShopProject.Application/"]
COPY ["ShopProject.Infrastructure/ShopProject.Infrastructure.csproj", "ShopProject.Infrastructure/"]
COPY ["ShopProject.API/ShopProject.API.csproj", "ShopProject.API/"]
COPY ["ShopApp.Application.Tests/ShopApp.Application.Tests.csproj", "ShopApp.Application.Tests/"]

# Step B: Restore NuGet dependencies
RUN dotnet restore "ShopProject.sln"

# Step C: Copy remaining source code and build
COPY . .
WORKDIR "/src/ShopProject.API"
RUN dotnet build "ShopProject.API.csproj" -c $BUILD_CONFIGURATION -o /app/build --no-restore

# ==========================================
# 3. Publish Stage
# ==========================================
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "ShopProject.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false --no-build

# ==========================================
# 4. Final Production Runtime Image
# ==========================================
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

# Set execution entrypoint
ENTRYPOINT ["dotnet", "ShopProject.API.dll"]
