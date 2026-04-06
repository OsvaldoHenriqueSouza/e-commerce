using ECommerce.Pedidos.Aplicacao.Contratos.Persistencia;
using ECommerce.Pedidos.Aplicacao.Contratos.Cache;
using ECommerce.Pedidos.Aplicacao.Resultados;
using ECommerce.Pedidos.Dominio.Entidades;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ECommerce.Pedidos.Aplicacao.CasosDeUso.Pedidos.AlterarPedido;

public sealed class AlterarPedidoHandler : IRequestHandler<AlterarPedidoComando, ResultadoAplicacao<AlterarPedidoResposta>>
{
    private readonly IPedidoRepositorio _pedidoRepositorio;
    private readonly IPedidoCache _pedidoCache;
    private readonly ILogger<AlterarPedidoHandler> _logger;

    public AlterarPedidoHandler(IPedidoRepositorio pedidoRepositorio, IPedidoCache pedidoCache, ILogger<AlterarPedidoHandler> logger)
    {
        _pedidoRepositorio = pedidoRepositorio;
        _pedidoCache = pedidoCache;
        _logger = logger;
    }

    public async Task<ResultadoAplicacao<AlterarPedidoResposta>> Handle(AlterarPedidoComando request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Alterando pedido {PedidoId}", request.PedidoId);

        var pedido = await _pedidoRepositorio.ObterPorIdAsync(request.PedidoId, cancellationToken);

        if (pedido is null)
        {
            _logger.LogWarning("Pedido {PedidoId} não encontrado para alteração", request.PedidoId);
            return ResultadoAplicacao<AlterarPedidoResposta>.Falha("pedido.nao_encontrado", "O pedido informado não foi encontrado.");
        }

        var itensResultado = request.Itens
            .Select(i => ItemPedido.Criar(i.ProdutoId, i.NomeProduto, i.PrecoUnitario, i.Quantidade))
            .ToList();

        var errosItens = itensResultado
            .Where(r => !r.Sucesso)
            .Where(r => r.Erro is not null)
            .Select(r => new ErroAplicacao(r.Erro!.Codigo, r.Erro!.Mensagem))
            .ToList();

        if (errosItens.Count > 0)
        {
            _logger.LogWarning("Falha ao alterar pedido {PedidoId}: {QtdErros} erros nos itens", request.PedidoId, errosItens.Count);
            return ResultadoAplicacao<AlterarPedidoResposta>.Falha(errosItens);
        }

        var itens = itensResultado.Select(r => r.Valor!).ToList();

        var alterarResultado = pedido.AlterarItens(itens);

        if (!alterarResultado.Sucesso)
        {
            var erro = alterarResultado.Erro;
            _logger.LogWarning("Falha ao alterar pedido {PedidoId}: {Codigo}", request.PedidoId, erro?.Codigo);
            return ResultadoAplicacao<AlterarPedidoResposta>.Falha(
                erro?.Codigo ?? "pedido.alteracao_falhou",
                erro?.Mensagem ?? "Falha ao alterar o pedido.");
        }

        await _pedidoRepositorio.AtualizarAsync(pedido, cancellationToken);

        _pedidoCache.InvalidarPorPedidoId(pedido.Id);

        _logger.LogInformation("Pedido {PedidoId} alterado com sucesso. Novo valor total: {ValorTotal}", pedido.Id, pedido.ValorTotal);

        return ResultadoAplicacao<AlterarPedidoResposta>.Ok(new AlterarPedidoResposta(
            pedido.Id,
            pedido.Status,
            pedido.ValorTotal));
    }
}
