FROM mcr.microsoft.com/dotnet/sdk:8.0-alpine AS build
WORKDIR /src

COPY PlazaHub.sln ./
COPY src/PlazaHub.SharedKernel/PlazaHub.SharedKernel.csproj src/PlazaHub.SharedKernel/
COPY src/PlazaHub.Domain/PlazaHub.Domain.csproj src/PlazaHub.Domain/
COPY src/PlazaHub.Application/PlazaHub.Application.csproj src/PlazaHub.Application/
COPY src/PlazaHub.Infrastructure/PlazaHub.Infrastructure.csproj src/PlazaHub.Infrastructure/
COPY src/PlazaHub.Api/PlazaHub.Api.csproj src/PlazaHub.Api/

RUN dotnet restore src/PlazaHub.Api/PlazaHub.Api.csproj

COPY src/ src/

RUN dotnet publish src/PlazaHub.Api/PlazaHub.Api.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0-alpine AS runtime
WORKDIR /app
EXPOSE 8080

RUN addgroup -S plazahub && adduser -S plazahub -G plazahub

COPY --from=build /app/publish .
RUN chown -R plazahub:plazahub /app

USER plazahub

ENTRYPOINT ["dotnet", "PlazaHub.Api.dll"]
