using ECommerce.Pedidos.Aplicacao.Contratos.Persistencia;
using ECommerce.Pedidos.Aplicacao.Contratos.Cache;
using ECommerce.Pedidos.Aplicacao.Resultados;
using ECommerce.Pedidos.Dominio.Entidades;
using MediatR;

namespace ECommerce.Pedidos.Aplicacao.CasosDeUso.Pedidos.AlterarPedido;

public sealed class AlterarPedidoHandler : IRequestHandler<AlterarPedidoComando, ResultadoAplicacao<AlterarPedidoResposta>>
{
    private readonly IPedidoRepositorio _pedidoRepositorio;
    private readonly IPedidoCache _pedidoCache;

    public AlterarPedidoHandler(IPedidoRepositorio pedidoRepositorio, IPedidoCache pedidoCache)
    {
        _pedidoRepositorio = pedidoRepositorio;
        _pedidoCache = pedidoCache;
    }

    public async Task<ResultadoAplicacao<AlterarPedidoResposta>> Handle(AlterarPedidoComando request, CancellationToken cancellationToken)
    {
        var pedido = await _pedidoRepositorio.ObterPorIdAsync(request.PedidoId, cancellationToken);

        if (pedido is null)
        {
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
            return ResultadoAplicacao<AlterarPedidoResposta>.Falha(errosItens);
        }

        var itens = itensResultado.Select(r => r.Valor!).ToList();

        var alterarResultado = pedido.AlterarItens(itens);

        if (!alterarResultado.Sucesso)
        {
            var erro = alterarResultado.Erro;
            return ResultadoAplicacao<AlterarPedidoResposta>.Falha(
                erro?.Codigo ?? "pedido.alteracao_falhou",
                erro?.Mensagem ?? "Falha ao alterar o pedido.");
        }

        await _pedidoRepositorio.AtualizarAsync(pedido, cancellationToken);

        _pedidoCache.InvalidarPorPedidoId(pedido.Id);

        return ResultadoAplicacao<AlterarPedidoResposta>.Ok(new AlterarPedidoResposta(
            pedido.Id,
            pedido.Status,
            pedido.ValorTotal));
    }
}
