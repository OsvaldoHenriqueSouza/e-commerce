using ECommerce.Pedidos.Dominio.Enumeracoes;

namespace ECommerce.Pedidos.Aplicacao.CasosDeUso.Pedidos.CriarPedido;

public sealed record CriarPedidoResposta(
    Guid PedidoId,
    StatusPedido Status,
    decimal ValorTotal
);
