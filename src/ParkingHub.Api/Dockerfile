FROM mcr.microsoft.com/dotnet/sdk:8.0-alpine AS build
WORKDIR /src

COPY ParkingHub.sln ./
COPY src/ParkingHub.SharedKernel/ParkingHub.SharedKernel.csproj src/ParkingHub.SharedKernel/
COPY src/ParkingHub.Domain/ParkingHub.Domain.csproj src/ParkingHub.Domain/
COPY src/ParkingHub.Application/ParkingHub.Application.csproj src/ParkingHub.Application/
COPY src/ParkingHub.Infrastructure/ParkingHub.Infrastructure.csproj src/ParkingHub.Infrastructure/
COPY src/ParkingHub.Api/ParkingHub.Api.csproj src/ParkingHub.Api/
COPY src/ParkingHub.Tests.Unit/ParkingHub.Tests.Unit.csproj src/ParkingHub.Tests.Unit/
COPY src/ParkingHub.Tests.Integration/ParkingHub.Tests.Integration.csproj src/ParkingHub.Tests.Integration/

RUN dotnet restore src/ParkingHub.Api/ParkingHub.Api.csproj

COPY src/ src/

RUN dotnet publish src/ParkingHub.Api/ParkingHub.Api.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0-alpine AS runtime
WORKDIR /app
EXPOSE 8080

RUN addgroup -S aparkio && adduser -S aparkio -G aparkio
RUN mkdir -p /app/uploads && chown aparkio:aparkio /app/uploads

COPY --from=build /app/publish .
RUN chown -R aparkio:aparkio /app

USER aparkio

ENTRYPOINT ["dotnet", "ParkingHub.Api.dll"]
