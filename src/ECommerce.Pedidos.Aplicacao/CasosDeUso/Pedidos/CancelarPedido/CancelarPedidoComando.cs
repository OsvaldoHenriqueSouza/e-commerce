using ECommerce.Pedidos.Aplicacao.Mediator.Abstracoes;

namespace ECommerce.Pedidos.Aplicacao.CasosDeUso.Pedidos.CancelarPedido;

public sealed record CancelarPedidoComando(Guid PedidoId) : IComando<CancelarPedidoResposta>;
