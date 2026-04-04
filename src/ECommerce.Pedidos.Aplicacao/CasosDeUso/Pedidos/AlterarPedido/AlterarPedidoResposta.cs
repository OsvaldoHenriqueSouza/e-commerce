using ECommerce.Pedidos.Dominio.Enumeracoes;

namespace ECommerce.Pedidos.Aplicacao.CasosDeUso.Pedidos.AlterarPedido;

public sealed record AlterarPedidoResposta(
    Guid PedidoId,
    StatusPedido Status,
    decimal ValorTotal
);
