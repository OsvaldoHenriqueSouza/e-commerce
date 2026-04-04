using ECommerce.Pedidos.Dominio.Enumeracoes;

namespace ECommerce.Pedidos.Aplicacao.CasosDeUso.Pedidos.ListarPedidos;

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
