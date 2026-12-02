# Stage 1: Base Runtime Image
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base

WORKDIR /app

EXPOSE 8080

ENV ASPNETCORE_HTTP_PORTS=8080

USER $APP_UID


# Stage 2: Build Application
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

ARG BUILD_CONFIGURATION=Release

WORKDIR /src

# Copy project file
COPY ["LibrarySystem.Api/LibrarySystem.Api.csproj", "LibrarySystem.Api/"]

# Restore NuGet packages
RUN dotnet restore "LibrarySystem.Api/LibrarySystem.Api.csproj"

# Copy source code
COPY . .

WORKDIR /src/LibrarySystem.Api

# Publish application
RUN dotnet publish "LibrarySystem.Api.csproj" \
    -c $BUILD_CONFIGURATION \
    -o /app/publish \
    --no-restore \
    /p:UseAppHost=false


# Stage 3: Final Runtime Image
FROM base AS final

WORKDIR /app

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "LibrarySystem.Api.dll"]