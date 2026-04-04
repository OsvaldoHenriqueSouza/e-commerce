using ECommerce.Pedidos.Aplicacao.Mediator.Abstracoes;

namespace ECommerce.Pedidos.Aplicacao.CasosDeUso.Pedidos.ObterPedidoPorId;

public sealed record ObterPedidoPorIdConsulta(Guid PedidoId) : IConsulta<ObterPedidoPorIdResposta>;
