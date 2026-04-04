using ECommerce.Pedidos.Aplicacao.Contratos.Persistencia;
using ECommerce.Pedidos.Aplicacao.Resultados;
using ECommerce.Pedidos.Dominio.Entidades;
using MediatR;

namespace ECommerce.Pedidos.Aplicacao.CasosDeUso.Pedidos.CriarPedido;

public sealed class CriarPedidoHandler : IRequestHandler<CriarPedidoComando, ResultadoAplicacao<CriarPedidoResposta>>
{
    private readonly IPedidoRepositorio _pedidoRepositorio;

    public CriarPedidoHandler(IPedidoRepositorio pedidoRepositorio)
    {
        _pedidoRepositorio = pedidoRepositorio;
    }

    public async Task<ResultadoAplicacao<CriarPedidoResposta>> Handle(CriarPedidoComando request, CancellationToken cancellationToken)
    {
        var resultadoComprador = Comprador.Criar(request.CompradorId, request.NomeComprador);

        if (!resultadoComprador.Sucesso)
        {
            return ResultadoAplicacao<CriarPedidoResposta>.Falha(
                resultadoComprador.Erro!.Codigo,
                resultadoComprador.Erro!.Mensagem);
        }

        var itens = new List<ItemPedido>(request.Itens.Count);

        foreach (var item in request.Itens)
        {
            var resultadoItem = ItemPedido.Criar(item.ProdutoId, item.NomeProduto, item.PrecoUnitario, item.Quantidade);

            if (!resultadoItem.Sucesso)
            {
                return ResultadoAplicacao<CriarPedidoResposta>.Falha(
                    resultadoItem.Erro!.Codigo,
                    resultadoItem.Erro!.Mensagem);
            }

            itens.Add(resultadoItem.Valor!);
        }

        var pedidoId = Guid.NewGuid();
        var resultadoPedido = Pedido.Criar(pedidoId, resultadoComprador.Valor!, itens);

        if (!resultadoPedido.Sucesso)
        {
            return ResultadoAplicacao<CriarPedidoResposta>.Falha(
                resultadoPedido.Erro!.Codigo,
                resultadoPedido.Erro!.Mensagem);
        }

        await _pedidoRepositorio.CriarAsync(resultadoPedido.Valor!, cancellationToken);

        var resposta = new CriarPedidoResposta(
            resultadoPedido.Valor!.Id,
            resultadoPedido.Valor!.Status,
            resultadoPedido.Valor!.ValorTotal);

        return ResultadoAplicacao<CriarPedidoResposta>.Ok(resposta);
    }
}
