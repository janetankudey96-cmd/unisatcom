FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY backend/src/UniSatCom.Retailer.Domain/UniSatCom.Retailer.Domain.csproj backend/src/UniSatCom.Retailer.Domain/
COPY backend/src/UniSatCom.Retailer.Application/UniSatCom.Retailer.Application.csproj backend/src/UniSatCom.Retailer.Application/
COPY backend/src/UniSatCom.Retailer.Infrastructure/UniSatCom.Retailer.Infrastructure.csproj backend/src/UniSatCom.Retailer.Infrastructure/
COPY backend/src/UniSatCom.Retailer.Api/UniSatCom.Retailer.Api.csproj backend/src/UniSatCom.Retailer.Api/
RUN dotnet restore backend/src/UniSatCom.Retailer.Api/UniSatCom.Retailer.Api.csproj
COPY . .
RUN dotnet publish backend/src/UniSatCom.Retailer.Api/UniSatCom.Retailer.Api.csproj --configuration Release --no-restore --output /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
USER $APP_UID
EXPOSE 8080
ENV ASPNETCORE_HTTP_PORTS=8080
ENTRYPOINT ["dotnet", "UniSatCom.Retailer.Api.dll"]
