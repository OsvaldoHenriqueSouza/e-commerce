using ECommerce.Pedidos.Aplicacao.Contratos.Persistencia;
using ECommerce.Pedidos.Aplicacao.Resultados;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ECommerce.Pedidos.Aplicacao.CasosDeUso.Pedidos.ObterPedidoPorId;

public sealed class ObterPedidoPorIdHandler : IRequestHandler<ObterPedidoPorIdConsulta, ResultadoAplicacao<ObterPedidoPorIdResposta>>
{
    private readonly IPedidoRepositorio _pedidoRepositorio;
    private readonly ILogger<ObterPedidoPorIdHandler> _logger;

    public ObterPedidoPorIdHandler(IPedidoRepositorio pedidoRepositorio, ILogger<ObterPedidoPorIdHandler> logger)
    {
        _pedidoRepositorio = pedidoRepositorio;
        _logger = logger;
    }

    public async Task<ResultadoAplicacao<ObterPedidoPorIdResposta>> Handle(ObterPedidoPorIdConsulta request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Obtendo pedido {PedidoId}", request.PedidoId);

        if (request.PedidoId == Guid.Empty)
        {
            return ResultadoAplicacao<ObterPedidoPorIdResposta>.Falha("pedido.id_invalido", "Id do pedido é obrigatório.");
        }

        var pedido = await _pedidoRepositorio.ObterPorIdAsync(request.PedidoId, cancellationToken);

        if (pedido is null)
        {
            _logger.LogWarning("Pedido {PedidoId} não encontrado", request.PedidoId);
            return ResultadoAplicacao<ObterPedidoPorIdResposta>.Falha("pedido.nao_encontrado", "Pedido não encontrado.");
        }

        var itens = pedido.Itens
            .Select(i => new ObterPedidoPorIdItemResposta(
                i.ProdutoId,
                i.NomeProduto,
                i.PrecoUnitario,
                i.Quantidade,
                i.Subtotal))
            .ToList();

        var resposta = new ObterPedidoPorIdResposta(
            pedido.Id,
            pedido.Status,
            pedido.DataCriacaoUtc,
            pedido.Comprador.Id,
            pedido.Comprador.Nome,
            pedido.ValorTotal,
            itens);

        return ResultadoAplicacao<ObterPedidoPorIdResposta>.Ok(resposta);
    }
}
