namespace ECommerce.Pedidos.Api.Contratos.Pedidos;

public sealed record CriarPedidoRequisicao(
    Guid CompradorId,
    string NomeComprador,
    IReadOnlyList<CriarPedidoItemRequisicao> Itens
);

public sealed record CriarPedidoItemRequisicao(
    Guid ProdutoId,
    string NomeProduto,
    decimal PrecoUnitario,
    int Quantidade
);
