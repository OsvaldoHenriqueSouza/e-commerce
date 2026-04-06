# ECommerce.Pedidos

API REST para gestão de pedidos de e-commerce, construída com Clean Architecture em .NET 8.

## Funcionalidades

- Criação de pedido
- Busca por ID
- Listagem com filtros (comprador, status)
- Alteração de itens
- Cancelamento lógico (soft delete)
- Cache em consultas (MemoryCache via MediatR pipeline)

## Arquitetura

O projeto segue **Clean Architecture** com separação em 4 camadas:

```
ECommerce.Pedidos.sln
├── src/
│   ├── ECommerce.Pedidos.Dominio        → Entidades, enums e regras de negócio
│   ├── ECommerce.Pedidos.Aplicacao      → Casos de uso (CQRS), contratos e validações
│   ├── ECommerce.Pedidos.Infraestrutura → Persistência (EF Core), repositórios e cache
│   └── ECommerce.Pedidos.Api            → Controllers, DTOs de API e configuração
└── tests/
    └── ECommerce.Pedidos.Testes         → Testes de unidade (xUnit)
```

### Fluxo de dependências

```
Api → Aplicação → Domínio
Api → Infraestrutura → Aplicação → Domínio
```

O **Domínio** não depende de nenhuma camada externa (entidades ricas com regras encapsuladas).

### Padrões utilizados

| Padrão | Implementação |
|---|---|
| **CQRS** | Separação entre Comandos (escrita) e Consultas (leitura) via MediatR |
| **Mediator** | MediatR como barramento de mensagens entre API e casos de uso |
| **Result Pattern** | `ResultadoDominio` e `ResultadoAplicacao` — sem exceções para controle de fluxo |
| **Problem Details (RFC 7807)** | Erros HTTP retornados como `ProblemDetails` com lista de erros estruturados |
| **Pipeline Behaviors** | Validação (FluentValidation) e Cache executados automaticamente no pipeline do MediatR |
| **Repository Pattern** | `IPedidoRepositorio` (escrita) e `IConsultaPedidos` (leitura) |

### Cancelamento lógico

O endpoint `DELETE /api/v1/orders/{id}` realiza **cancelamento lógico**: muda o status do pedido para `Cancelado` sem remover o registro do banco. Isso preserva o histórico de pedidos para auditoria e relatórios.

### Regras de transição de status

```
Iniciado → Processado → Enviado
    ↓           ↓
 Cancelado   Cancelado
```

- Apenas pedidos **não processados** (status Iniciado) podem ser alterados
- Apenas pedidos **iniciados ou processados** podem ser cancelados
- Apenas pedidos **processados** podem ser enviados

## Pré-requisitos

### Execução local

- .NET SDK 8
- SQL Server LocalDB (ou SQL Server)

### Execução com Docker

- Docker e Docker Compose

## Rodar com Docker (recomendado)

```bash
docker compose up --build
```

A API sobe em `http://localhost:5140` com SQL Server já configurado e pronto.

Para parar:

```bash
docker compose down
```

Para parar e remover os dados do banco:

```bash
docker compose down -v
```

## Rodar localmente (sem Docker)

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

A API sobe (por padrão) em `http://localhost:5140`.

## Configuração do banco

A connection string em desenvolvimento fica em:

- `src/ECommerce.Pedidos.Api/appsettings.Development.json`

Por padrão:

- `Server=(localdb)\\MSSQLLocalDB;Database=ECommercePedidos;Trusted_Connection=True;TrustServerCertificate=True`

No Docker, a connection string é injetada automaticamente via variável de ambiente no `docker-compose.yml`.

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

## Documentação da API

### Swagger UI (ambiente de desenvolvimento)

- `http://localhost:5140/swagger`

### OpenAPI Spec (sempre disponível)

- `http://localhost:5140/swagger/v1/swagger.json`

A especificação OpenAPI é gerada independentemente da UI interativa e está sempre disponível, inclusive em produção.

## Endpoints principais (v1)

Base: `http://localhost:5140/api/v1/orders`

### Criar pedido

`POST /api/v1/orders`

```bash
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

### Obter pedido por ID

`GET /api/v1/orders/{id}`

```bash
curl http://localhost:5140/api/v1/orders/SEU_PEDIDO_ID
```

### Listar pedidos

`GET /api/v1/orders?compradorId={guid}&status={status}`

- `status`: `Iniciado | Processado | Enviado | Cancelado`

```bash
curl "http://localhost:5140/api/v1/orders?compradorId=11111111-1111-1111-1111-111111111111&status=Iniciado"
```

### Alterar pedido

`PUT /api/v1/orders/{id}`

```bash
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

```bash
curl -X DELETE http://localhost:5140/api/v1/orders/SEU_PEDIDO_ID
```

## Rodar testes

```powershell
dotnet test
```
