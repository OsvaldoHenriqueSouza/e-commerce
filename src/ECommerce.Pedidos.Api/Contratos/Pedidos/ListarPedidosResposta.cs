using ECommerce.Pedidos.Dominio.Enumeracoes;

namespace ECommerce.Pedidos.Api.Contratos.Pedidos;

public sealed record ListarPedidosResposta(
    IReadOnlyList<ListarPedidosPedidoResposta> Pedidos
);

public sealed record ListarPedidosPedidoResposta(
    Guid PedidoId,
    StatusPedido Status,
    DateTimeOffset DataCriacaoUtc,
    Guid CompradorId,
    string NomeComprador,
    decimal ValorTotal
);
