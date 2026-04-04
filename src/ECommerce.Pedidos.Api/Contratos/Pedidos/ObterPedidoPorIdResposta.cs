using ECommerce.Pedidos.Dominio.Enumeracoes;

namespace ECommerce.Pedidos.Api.Contratos.Pedidos;

public sealed record ObterPedidoPorIdResposta(
    Guid PedidoId,
    StatusPedido Status,
    DateTimeOffset DataCriacaoUtc,
    Guid CompradorId,
    string NomeComprador,
    decimal ValorTotal,
    IReadOnlyList<ObterPedidoPorIdItemResposta> Itens
);

public sealed record ObterPedidoPorIdItemResposta(
    Guid ProdutoId,
    string NomeProduto,
    decimal PrecoUnitario,
    int Quantidade,
    decimal Subtotal
);
