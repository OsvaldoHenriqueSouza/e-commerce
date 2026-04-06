using ECommerce.Pedidos.Aplicacao.Contratos.Persistencia;
using ECommerce.Pedidos.Aplicacao.Contratos.Persistencia.Filtros;
using ECommerce.Pedidos.Aplicacao.Contratos.Cache;
using ECommerce.Pedidos.Aplicacao.Resultados;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ECommerce.Pedidos.Aplicacao.CasosDeUso.Pedidos.ListarPedidos;

public sealed class ListarPedidosHandler : IRequestHandler<ListarPedidosConsulta, ResultadoAplicacao<ListarPedidosResposta>>
{
    private readonly IConsultaPedidos _consultaPedidos;
    private readonly IPedidoCache _pedidoCache;
    private readonly ILogger<ListarPedidosHandler> _logger;

    public ListarPedidosHandler(IConsultaPedidos consultaPedidos, IPedidoCache pedidoCache, ILogger<ListarPedidosHandler> logger)
    {
        _consultaPedidos = consultaPedidos;
        _pedidoCache = pedidoCache;
        _logger = logger;
    }

    public async Task<ResultadoAplicacao<ListarPedidosResposta>> Handle(ListarPedidosConsulta request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Listando pedidos. Filtros: CompradorId={CompradorId}, Status={Status}", request.CompradorId, request.Status);

        _pedidoCache.RegistrarChaveListagem(request.ChaveCache);

        var filtro = new FiltroListagemPedidos(
            request.CompradorId,
            request.Status,
            DataCriacaoInicioUtc: null,
            DataCriacaoFimUtc: null);

        var pedidos = await _consultaPedidos.ListarAsync(filtro, cancellationToken);

        _logger.LogInformation("Listagem retornou {Count} pedidos", pedidos.Count);

        var resposta = new ListarPedidosResposta(
            pedidos.Select(p => new PedidoResumoResposta(
                p.Id,
                p.Status,
                p.DataCriacaoUtc,
                p.Comprador.Id,
                p.Comprador.Nome,
                p.ValorTotal)).ToList());

        return ResultadoAplicacao<ListarPedidosResposta>.Ok(resposta);
    }
}
