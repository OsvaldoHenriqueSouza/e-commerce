using ECommerce.Pedidos.Aplicacao.Resultados;
using MediatR;

namespace ECommerce.Pedidos.Aplicacao.Mediator.Abstracoes;

public interface IConsulta<TResposta> : IRequest<ResultadoAplicacao<TResposta>>;
