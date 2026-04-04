namespace ECommerce.Pedidos.Api.Contratos.Pedidos;

public sealed record AlterarPedidoRequisicao(
    IReadOnlyList<AlterarPedidoItemRequisicao> Itens
);

public sealed record AlterarPedidoItemRequisicao(
    Guid ProdutoId,
    string NomeProduto,
    decimal PrecoUnitario,
    int Quantidade
);
