using ECommerce.Pedidos.Aplicacao.Contratos.Persistencia;
using ECommerce.Pedidos.Aplicacao.Contratos.Persistencia.Filtros;
using ECommerce.Pedidos.Aplicacao.Contratos.Cache;
using ECommerce.Pedidos.Aplicacao.Resultados;
using MediatR;

namespace ECommerce.Pedidos.Aplicacao.CasosDeUso.Pedidos.ListarPedidos;

public sealed class ListarPedidosHandler : IRequestHandler<ListarPedidosConsulta, ResultadoAplicacao<ListarPedidosResposta>>
{
    private readonly IConsultaPedidos _consultaPedidos;
    private readonly IPedidoCache _pedidoCache;

    public ListarPedidosHandler(IConsultaPedidos consultaPedidos, IPedidoCache pedidoCache)
    {
        _consultaPedidos = consultaPedidos;
        _pedidoCache = pedidoCache;
    }

    public async Task<ResultadoAplicacao<ListarPedidosResposta>> Handle(ListarPedidosConsulta request, CancellationToken cancellationToken)
    {
        _pedidoCache.RegistrarChaveListagem(request.ChaveCache);

        var filtro = new FiltroListagemPedidos(
            request.CompradorId,
            request.Status,
            DataCriacaoInicioUtc: null,
            DataCriacaoFimUtc: null);

        var pedidos = await _consultaPedidos.ListarAsync(filtro, cancellationToken);

        var resposta = new ListarPedidosResposta(
            pedidos.Select(p => new ListarPedidosPedidoResposta(
                p.Id,
                p.Status,
                p.DataCriacaoUtc,
                p.Comprador.Id,
                p.Comprador.Nome,
                p.ValorTotal)).ToList());

        return ResultadoAplicacao<ListarPedidosResposta>.Ok(resposta);
    }
}
