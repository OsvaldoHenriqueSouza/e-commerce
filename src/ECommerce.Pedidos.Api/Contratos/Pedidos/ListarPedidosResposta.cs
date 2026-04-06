using ECommerce.Pedidos.Dominio.Enumeracoes;

namespace ECommerce.Pedidos.Api.Contratos.Pedidos;

public sealed record ListarPedidosResposta(
    IReadOnlyList<PedidoResumoResposta> Pedidos
);

public sealed record PedidoResumoResposta(
    Guid PedidoId,
    StatusPedido Status,
    DateTimeOffset DataCriacaoUtc,
    Guid CompradorId,
    string NomeComprador,
    decimal ValorTotal
);
