using ECommerce.Pedidos.Aplicacao.Contratos.Persistencia;
using ECommerce.Pedidos.Aplicacao.Contratos.Cache;
using ECommerce.Pedidos.Aplicacao.Resultados;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ECommerce.Pedidos.Aplicacao.CasosDeUso.Pedidos.CancelarPedido;

public sealed class CancelarPedidoHandler : IRequestHandler<CancelarPedidoComando, ResultadoAplicacao<CancelarPedidoResposta>>
{
    private readonly IPedidoRepositorio _pedidoRepositorio;
    private readonly IPedidoCache _pedidoCache;
    private readonly ILogger<CancelarPedidoHandler> _logger;

    public CancelarPedidoHandler(IPedidoRepositorio pedidoRepositorio, IPedidoCache pedidoCache, ILogger<CancelarPedidoHandler> logger)
    {
        _pedidoRepositorio = pedidoRepositorio;
        _pedidoCache = pedidoCache;
        _logger = logger;
    }

    public async Task<ResultadoAplicacao<CancelarPedidoResposta>> Handle(CancelarPedidoComando request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Cancelando pedido {PedidoId}", request.PedidoId);

        var pedido = await _pedidoRepositorio.ObterPorIdAsync(request.PedidoId, cancellationToken);

        if (pedido is null)
        {
            _logger.LogWarning("Pedido {PedidoId} não encontrado para cancelamento", request.PedidoId);
            return ResultadoAplicacao<CancelarPedidoResposta>.Falha("pedido.nao_encontrado", "O pedido informado não foi encontrado.");
        }

        var resultadoCancelar = pedido.Cancelar();

        if (!resultadoCancelar.Sucesso)
        {
            var erro = resultadoCancelar.Erro;
            _logger.LogWarning("Falha ao cancelar pedido {PedidoId}: {Codigo}", request.PedidoId, erro?.Codigo);
            return ResultadoAplicacao<CancelarPedidoResposta>.Falha(
                erro?.Codigo ?? "pedido.cancelamento_falhou",
                erro?.Mensagem ?? "Falha ao cancelar o pedido.");
        }

        await _pedidoRepositorio.AtualizarAsync(pedido, cancellationToken);

        _pedidoCache.InvalidarPorPedidoId(pedido.Id);

        _logger.LogInformation("Pedido {PedidoId} cancelado com sucesso", pedido.Id);

        return ResultadoAplicacao<CancelarPedidoResposta>.Ok(new CancelarPedidoResposta(pedido.Id));
    }
}
