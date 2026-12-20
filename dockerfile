# ---------- Build stage ----------
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj files first for better layer caching
COPY FakeStore.Api/*.csproj FakeStore.Api/
RUN dotnet restore FakeStore.Api/FakeStore.Api.csproj

# Copy the rest of the source
COPY . .

# Publish
RUN dotnet publish FakeStore.Api/FakeStore.Api.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

# ---------- Runtime stage ----------
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# Copy published output
COPY --from=build /app/publish .

# Run as non-root user (built-in image user)
USER app

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["dotnet", "FakeStore.Api.dll"]