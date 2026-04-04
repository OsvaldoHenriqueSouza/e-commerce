using ECommerce.Pedidos.Aplicacao.Contratos.Persistencia;
using ECommerce.Pedidos.Aplicacao.Contratos.Cache;
using ECommerce.Pedidos.Aplicacao.Resultados;
using MediatR;

namespace ECommerce.Pedidos.Aplicacao.CasosDeUso.Pedidos.CancelarPedido;

public sealed class CancelarPedidoHandler : IRequestHandler<CancelarPedidoComando, ResultadoAplicacao<CancelarPedidoResposta>>
{
    private readonly IPedidoRepositorio _pedidoRepositorio;
    private readonly IPedidoCache _pedidoCache;

    public CancelarPedidoHandler(IPedidoRepositorio pedidoRepositorio, IPedidoCache pedidoCache)
    {
        _pedidoRepositorio = pedidoRepositorio;
        _pedidoCache = pedidoCache;
    }

    public async Task<ResultadoAplicacao<CancelarPedidoResposta>> Handle(CancelarPedidoComando request, CancellationToken cancellationToken)
    {
        var pedido = await _pedidoRepositorio.ObterPorIdAsync(request.PedidoId, cancellationToken);

        if (pedido is null)
        {
            return ResultadoAplicacao<CancelarPedidoResposta>.Falha("pedido.nao_encontrado", "O pedido informado não foi encontrado.");
        }

        var resultadoCancelar = pedido.Cancelar();

        if (!resultadoCancelar.Sucesso)
        {
            var erro = resultadoCancelar.Erro;
            return ResultadoAplicacao<CancelarPedidoResposta>.Falha(
                erro?.Codigo ?? "pedido.cancelamento_falhou",
                erro?.Mensagem ?? "Falha ao cancelar o pedido.");
        }

        await _pedidoRepositorio.AtualizarAsync(pedido, cancellationToken);

        _pedidoCache.InvalidarPorPedidoId(pedido.Id);

        return ResultadoAplicacao<CancelarPedidoResposta>.Ok(new CancelarPedidoResposta(pedido.Id));
    }
}
