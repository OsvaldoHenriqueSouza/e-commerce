FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ECommerce.Pedidos.sln .
COPY src/ECommerce.Pedidos.Api/ECommerce.Pedidos.Api.csproj src/ECommerce.Pedidos.Api/
COPY src/ECommerce.Pedidos.Aplicacao/ECommerce.Pedidos.Aplicacao.csproj src/ECommerce.Pedidos.Aplicacao/
COPY src/ECommerce.Pedidos.Dominio/ECommerce.Pedidos.Dominio.csproj src/ECommerce.Pedidos.Dominio/
COPY src/ECommerce.Pedidos.Infraestrutura/ECommerce.Pedidos.Infraestrutura.csproj src/ECommerce.Pedidos.Infraestrutura/
COPY tests/ECommerce.Pedidos.Testes/ECommerce.Pedidos.Testes.csproj tests/ECommerce.Pedidos.Testes/

RUN dotnet restore

COPY . .

RUN dotnet test --no-restore -c Release --verbosity minimal

RUN dotnet publish src/ECommerce.Pedidos.Api -c Release -o /app/publish --no-restore

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ECommerce.Pedidos.Api.dll"]
