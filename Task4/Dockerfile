# Build from the repository root:
# docker build -f Task4/Dockerfile -t order-service:local .
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY PartA/DistributedCacheSample/DistributedCacheSample.csproj PartA/DistributedCacheSample/
RUN dotnet restore PartA/DistributedCacheSample/DistributedCacheSample.csproj

COPY PartA/DistributedCacheSample/ PartA/DistributedCacheSample/
RUN dotnet publish PartA/DistributedCacheSample/DistributedCacheSample.csproj \
    --configuration Release --no-restore --output /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "DistributedCacheSample.dll"]
