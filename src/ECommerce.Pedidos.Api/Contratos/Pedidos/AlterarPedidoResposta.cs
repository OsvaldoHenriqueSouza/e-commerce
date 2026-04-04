using ECommerce.Pedidos.Dominio.Enumeracoes;

namespace ECommerce.Pedidos.Api.Contratos.Pedidos;

public sealed record AlterarPedidoResposta(
    Guid PedidoId,
    StatusPedido Status,
    decimal ValorTotal
);
