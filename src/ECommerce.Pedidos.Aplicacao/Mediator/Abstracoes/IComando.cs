using ECommerce.Pedidos.Aplicacao.Resultados;
using MediatR;

namespace ECommerce.Pedidos.Aplicacao.Mediator.Abstracoes;

public interface IComando : IRequest<ResultadoAplicacao>;

public interface IComando<TResposta> : IRequest<ResultadoAplicacao<TResposta>>;
