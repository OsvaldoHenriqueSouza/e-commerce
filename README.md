# ECommerce.Pedidos

API REST para gestão de pedidos (Clean Architecture) com:

- Criação de pedido
- Busca por id
- Listagem com filtros
- Alteração de itens
- Cancelamento lógico
- Cache em consultas (MemoryCache via MediatR pipeline)

## Pré-requisitos

- .NET SDK 8
- SQL Server LocalDB (ou SQL Server) disponível

## Configuração do banco

A connection string em desenvolvimento fica em:

- `src/ECommerce.Pedidos.Api/appsettings.Development.json`

Por padrão:

- `Server=(localdb)\\MSSQLLocalDB;Database=ECommercePedidos;Trusted_Connection=True;TrustServerCertificate=True`

## Rodar do zero (passo-a-passo)

1. Restaurar dependências

```powershell
dotnet restore
```

2. Restaurar ferramentas locais (EF Core)

```powershell
dotnet tool restore
```

3. Aplicar migrations (cria banco e tabelas)

```powershell
dotnet tool run dotnet-ef database update --project src\\ECommerce.Pedidos.Infraestrutura --startup-project src\\ECommerce.Pedidos.Api --context PedidosDbContext
```

4. Subir a API

```powershell
dotnet run --project src\\ECommerce.Pedidos.Api
```

A API sobe (por padrão) em:

- `http://localhost:5140`

## Seed mínimo (Comprador + Produtos)

Ao iniciar a API, após aplicar migrations, um seed mínimo é executado de forma idempotente:

- Comprador:
  - Id: `11111111-1111-1111-1111-111111111111`
  - Nome: `Comprador Seed`

- Produtos:
  - Id: `22222222-2222-2222-2222-222222222222` (Produto Seed A, Preço 10.00)
  - Id: `33333333-3333-3333-3333-333333333333` (Produto Seed B, Preço 25.50)

Observação: atualmente os endpoints de pedido recebem os dados do produto no payload do pedido (id/nome/preço) e não consultam a tabela de produtos; o seed existe para viabilizar uma base mínima e evolução futura.

## Health check

- `GET /health`

Exemplo:

```powershell
curl http://localhost:5140/health
```

## Swagger

Em Development:

- `http://localhost:5140/swagger`

## Endpoints principais (v1)

Base:

- `http://localhost:5140/api/v1/orders`

### Criar pedido

`POST /api/v1/orders`

Exemplo:

```powershell
curl -X POST http://localhost:5140/api/v1/orders \
  -H "Content-Type: application/json" \
  -d '{
    "compradorId": "11111111-1111-1111-1111-111111111111",
    "nomeComprador": "Comprador Seed",
    "itens": [
      {
        "produtoId": "22222222-2222-2222-2222-222222222222",
        "nomeProduto": "Produto Seed A",
        "precoUnitario": 10.00,
        "quantidade": 2
      }
    ]
  }'
```

### Obter pedido por id

`GET /api/v1/orders/{id}`

```powershell
curl http://localhost:5140/api/v1/orders/SEU_PEDIDO_ID
```

### Listar pedidos

`GET /api/v1/orders?compradorId={guid}&status={status}`

- `status`: `Iniciado | Processado | Enviado | Cancelado`

```powershell
curl "http://localhost:5140/api/v1/orders?compradorId=11111111-1111-1111-1111-111111111111&status=Iniciado"
```

### Alterar pedido

`PUT /api/v1/orders/{id}`

```powershell
curl -X PUT http://localhost:5140/api/v1/orders/SEU_PEDIDO_ID \
  -H "Content-Type: application/json" \
  -d '{
    "itens": [
      {
        "produtoId": "33333333-3333-3333-3333-333333333333",
        "nomeProduto": "Produto Seed B",
        "precoUnitario": 25.50,
        "quantidade": 1
      }
    ]
  }'
```

### Cancelar pedido (cancelamento lógico)

`DELETE /api/v1/orders/{id}`

```powershell
curl -X DELETE http://localhost:5140/api/v1/orders/SEU_PEDIDO_ID
```

## Rodar testes

```powershell
dotnet test -c Release
```
