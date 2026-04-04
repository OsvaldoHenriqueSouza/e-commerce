using ECommerce.Pedidos.Aplicacao.Contratos.Persistencia;
using ECommerce.Pedidos.Aplicacao.Contratos.Persistencia.Filtros;
using ECommerce.Pedidos.Aplicacao.Resultados;
using MediatR;

namespace ECommerce.Pedidos.Aplicacao.CasosDeUso.Pedidos.ListarPedidos;

public sealed class ListarPedidosHandler : IRequestHandler<ListarPedidosConsulta, ResultadoAplicacao<ListarPedidosResposta>>
{
    private readonly IConsultaPedidos _consultaPedidos;

    public ListarPedidosHandler(IConsultaPedidos consultaPedidos)
    {
        _consultaPedidos = consultaPedidos;
    }

    public async Task<ResultadoAplicacao<ListarPedidosResposta>> Handle(ListarPedidosConsulta request, CancellationToken cancellationToken)
    {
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
